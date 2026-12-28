using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Tushonka;

internal static class ControlPanel
{
    private sealed record Update(int Revision, Settings Settings);
    private static WebApplication? _host;
    private static readonly string Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    public static async Task<string> Start(Config config, CancellationToken stop)
    {
        var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ControlPanel).Assembly.GetName().Name,
            ContentRootPath = config.Root,
            Args = []
        });
        builder.Configuration.Sources.Clear();
        builder.Logging.ClearProviders();
        int port = int.TryParse(Environment.GetEnvironmentVariable("TTC_PORT"), out var configured)
            && configured is >= 1024 and <= 65535 ? configured : 17864;
        var url = $"http://127.0.0.1:{port}";
        builder.WebHost.ConfigureKestrel(server =>
        {
            server.Listen(IPAddress.Loopback,port);
            server.Limits.MaxRequestBodySize = 16384;
            server.AddServerHeader = false;
        });
        var app = builder.Build();
        using var reader = new StreamReader(typeof(ControlPanel).Assembly.GetManifestResourceStream("ttc.html")!);
        var html = (await reader.ReadToEndAsync(stop)).Replace("{{TOKEN}}",Token)
            .Replace("{{TTC_VERSION}}", Metadata.CurrentVersion)
            .Replace("{{DACARD_VERSION}}", typeof(DaCard.Server.ModMetadata).Assembly.GetName().Version!.ToString(3));
        app.Use(async (context,next) =>
        {
            var request = context.Request;
            var response = context.Response;
            response.Headers.CacheControl = "no-store";
            response.Headers.ContentSecurityPolicy = "default-src 'self'; style-src 'self' 'unsafe-inline'; script-src 'nonce-" + Token + "'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";
            response.Headers.XContentTypeOptions = "nosniff";
            if (request.Host.Value != $"127.0.0.1:{port}" ||
                (request.Headers.Origin.Count > 0 && request.Headers.Origin.ToString()!=url) ||
                (request.Headers["Sec-Fetch-Site"] == "cross-site" && request.Path!="/"))
            {
                response.StatusCode = 403;
                return;
            }
            await next(context);
        });
        app.MapGet("/",()=>Results.Content(html,"text/html; charset=utf-8"));
        app.MapGet("/pack{index:int}.png",(int index)=>index is >=0 and <5
            ? Results.File(Path.Combine(config.Root,$"pack{index}.png"),"image/png") : Results.NotFound());
        app.MapGet("/settings",()=>Results.Json(config.State(),Config.Json));
        app.MapPut("/settings",async (HttpContext context) =>
        {
            var r = context.Request;
            if (r.Headers.Origin.ToString()!=url || r.Headers["X-TTC-Key"].ToString()!=Token || !r.HasJsonContentType())
                return Results.StatusCode(403);
            try
            {
                var update = await r.ReadFromJsonAsync<Update>(Config.Json,context.RequestAborted);
                if (update?.Settings == null) return Results.BadRequest("Missing settings.");
                return Results.Json(config.Save(update.Revision,update.Settings),Config.Json);
            }
            catch (InvalidDataException ex) { return Results.BadRequest(ex.Message); }
            catch (JsonException) { return Results.BadRequest("Invalid settings format."); }
            catch (InvalidOperationException ex) { return Results.Conflict(ex.Message); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { return Results.Problem("Cannot write settings.json. Check the mod folder permissions."); }
        });
        await app.StartAsync(stop);
        _host = app;
        return url;
    }
}
