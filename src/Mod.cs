using System.Reflection;
using DaCard.Server;
using DaCard.Server.Storage;
using Microsoft.Extensions.DependencyInjection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Generators.Loot;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace Tushonka;

public record Metadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.chazut.tushonkatradingcards";
    public string Name { get; init; } = "Tushonka Trading Cards";
    public string Author { get; init; } = "Chazut";
    public List<string>? Contributors { get; init; }
    internal static readonly string CurrentVersion = typeof(Metadata).Assembly.GetName().Version!.ToString(3);
    public SemanticVersioning.Version Version { get; init; } = new(CurrentVersion);
#if SPT5
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
#else
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.5");
#endif
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } =
        new() { ["com.guro.dacard"] = new("~3.0.0") };
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; }
}

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class MountCollection(ISptLogger<MountCollection> logger) : IOnLoad
{
    internal static Config Config = null!;
    internal static bool Mounted;

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        Config = new Config(System.IO.Path.GetDirectoryName(typeof(MountCollection).Assembly.Location)!);
        Config.Load();
        if (Config.Warning != null) logger.Warning("[TTC] " + Config.Warning);
        new OpenTtcCatalog().Enable();
        logger.Info("[TTC] Collection ready for DaCard.");
        return Task.CompletedTask;
    }

    // DaCard first prepares its own schema. Mount before DaCard builds its index and ledger.
    private sealed class OpenTtcCatalog : AbstractPatch
    {
        protected override MethodBase GetTargetMethod() => typeof(DaCardDatabase).GetMethod(nameof(DaCardDatabase.Open))!;

        [PatchPostfix]
        public static void Postfix(DaCardDatabase __instance, string? __result)
        {
            if (__result != null || !__instance.IsOpen) return;
            Catalog.Mount(__instance, Config);
            Mounted = true;
        }
    }
}

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class InitializeTtc(IServiceProvider services, ISptLogger<InitializeTtc> logger) : IOnLoad
{
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (!MountCollection.Mounted) throw new InvalidOperationException("[TTC] DaCard could not initialize the collection.");
        var config = MountCollection.Config;
        var index = services.GetRequiredService<CardIndex>();
        if (index.Cards.Values.Count(c=>c.CollectionId==Catalog.Id)!=600 ||
            index.Client.Packs.Count(p=>Settings.PackIds.Contains(p.Tpl))!=5)
            throw new InvalidOperationException("[TTC] Incomplete catalog. Check the original DaCard bundles and server logs.");
        var traders = services.GetRequiredService<TradersTable>();
        config.BuyRate = () => traders.TryGetValue(GeekTrader.Id, out var geek) &&
            geek.Base.LoyaltyLevels?.FirstOrDefault()?.BuyPriceCoefficient is double discount
                ? Math.Clamp(100d-discount,0d,100d) : null;
        TtcLoot.Split(services, index, config.Active, message => logger.Error(message));
        logger.Success($"[TTC] 600 editions, 5 packs. Independent loose roll {config.Active.Loose}%.");
        try
        {
            var url = await ControlPanel.Start(config, cancellationToken);
            logger.Success("[TTC] Settings -> " + url);
        }
        catch (Exception ex)
        {
            logger.Error("[TTC] Cards are available but the settings page failed to start. " + ex.Message);
        }
    }
}

internal sealed class TtcLoot : AbstractPatch
{
    private static Action<string,List<SpawnpointTemplate>>? _place;
    private static Action<string>? _error;
    protected override MethodBase GetTargetMethod() =>
        typeof(LocationLootGenerator).GetMethod(nameof(LocationLootGenerator.GenerateStaticContainers))!;

    // Use the original placement method on a second instance with its own pools.
    // The global instance keeps its existing settings and all other collections.
    internal static void Split(IServiceProvider services, CardIndex index, Settings options, Action<string> error)
    {
        var native = services.GetRequiredService<CardLoot>();
        var ttc = ActivatorUtilities.CreateInstance<CardLoot>(services);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        static FieldInfo Field(string name) => typeof(CardLoot).GetField(name,flags) ?? throw new MissingFieldException(name);
        var packsField = Field("_packs");
        var cardsField = Field("_cards");
        var packs = (List<(string Tpl, double Percent)>)packsField.GetValue(native)!;
        RarityRoller Pool(bool mine) => RarityRoller.Build(
            index.Cards.Values.Where(c=>(c.CollectionId==Catalog.Id)==mine).Select(c=>(c.Id,c.CollectionId,c.Rarity)),index.RaritiesOf);
        var other = Pool(false);
        var otherPacks = packs.Where(p=>!Settings.PackIds.Contains(p.Tpl)).ToList();
        var cardPool = Pool(true);
        cardsField.SetValue(ttc,cardPool);
        packsField.SetValue(ttc,packs.Where(p=>Settings.PackIds.Contains(p.Tpl)).ToList());
        Field("_cardPercent").SetValue(ttc, options.Loose);
        Field("_containers").SetValue(ttc, Settings.Bins.Where((_,i)=>options.Containers[i]).Select(id=>new MongoId(id)).ToHashSet());
        var place = typeof(CardLoot).GetMethod("AddCards",flags)!.CreateDelegate<Action<string,List<SpawnpointTemplate>>>(ttc);
        new TtcLoot().Enable();
        cardsField.SetValue(native,other);
        packsField.SetValue(native,otherPacks);
        _error = error;
        _place = place;
        if (options.ScavDrops.Any(rate => rate > 0))
            ScavLoot.Install(services, cardPool, options, error);
    }

    [PatchPostfix]
    public static void Postfix(string locationId, List<SpawnpointTemplate> __result)
    {
        try { _place?.Invoke(locationId,__result); }
        catch (Exception ex) { _error?.Invoke($"[TTC] Could not populate {locationId}. {ex}"); }
    }
}
