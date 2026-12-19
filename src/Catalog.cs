using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using DaCard.Server.Storage;
using Microsoft.Data.Sqlite;

namespace Tushonka;

// Only the in-memory copy is written. Keep the original mod folder and all non-TTC scopes.
internal static class Catalog
{
    internal const string Id = "7cc4c2b91ad4be8f24e491c3";
    private const string Digest = "A91BB51B4101B8F058E9D727977A92A0BBCEEE3DB5996EBC70A235F3FD42282F";
    private static SqliteConnection? _lifetime;

    public static void Mount(DaCardDatabase db, Config config)
    {
        if (_lifetime != null) throw new InvalidOperationException("TTC is already mounted.");
        var file = Path.Combine(config.Root, "catalog.json");
        var raw = File.ReadAllBytes(file);
        if (!Convert.ToHexString(SHA256.HashData(raw)).Equals(Digest))
            throw new InvalidDataException("Mismatched TTC catalog. Extract all files from the same release.");
        var catalog = JsonNode.Parse(raw)!.AsObject();
        var directory = Path.Combine(config.Root, "cards");
        var textures = Directory.EnumerateFiles(directory, "*.png").Select(Path.GetFileName).ToHashSet(StringComparer.Ordinal);
        var scope = Path.GetRelativePath(db.DataDir, directory).Replace('\\','/');
        if (Path.IsPathRooted(scope)) throw new InvalidDataException("Install both mods on the same volume.");
        foreach (var image in catalog["images"]!.AsArray())
        {
            var name = image!["set_id"] + "_" + image["channel"] + ".png";
            if (!textures.Contains(name)) throw new InvalidDataException("Missing TTC texture " + name);
            image["scope"] = scope;
        }
        Apply(catalog, config.Active);
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = "TTC-" + Guid.NewGuid().ToString("N"),
            Mode = SqliteOpenMode.Memory, Cache = SqliteCacheMode.Shared, Pooling = true
        }.ToString();
        var live = new SqliteConnection(connectionString);
        try
        {
            live.Open();
            using (var source = db.Connect()) source.BackupDatabase(live);
            Import(live, catalog);
            var connection = typeof(DaCardDatabase).GetField("_connectionString", BindingFlags.Instance | BindingFlags.NonPublic)
                ?? throw new MissingFieldException("DaCard database interface changed.");
            connection.SetValue(db, connectionString);
            _lifetime = live;
        }
        catch { live.Dispose(); throw; }
    }

    private static void Import(SqliteConnection db, JsonObject data)
    {
        // Keep links from other collections' packs. The IDs are stable when replacing an older TTC import.
        using var command = db.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys=OFF;";
        command.ExecuteNonQuery();
        using var tx = db.BeginTransaction();
        command.Transaction = tx;
        command.CommandText = """
            DELETE FROM images WHERE scope='collections/' || $id;
            DELETE FROM layers WHERE (owner_kind='collection' AND owner_id=$id)
                OR (owner_kind='card' AND owner_id IN (SELECT id FROM cards WHERE collection_id=$id));
            DELETE FROM binder_stickers WHERE collection_id=$id;
            DELETE FROM pack_cards WHERE pack_id IN (SELECT id FROM packs WHERE collection_id=$id);
            DELETE FROM pack_collections WHERE pack_id IN (SELECT id FROM packs WHERE collection_id=$id);
            DELETE FROM packs WHERE collection_id=$id;
            DELETE FROM cards WHERE collection_id=$id;
            DELETE FROM collections WHERE id=$id AND id_key='ttc.illustrated.v1';
            """;
        command.Parameters.AddWithValue("$id", Id);
        command.ExecuteNonQuery();
        void Insert(string table, JsonArray rows)
        {
            // Column names come exclusively from the digest-checked export. Values are bound as JSON.
            var columns = rows[0]!.AsObject().Select(p => p.Key).ToArray();
            var fields = string.Join(",", columns.Select(c => "\"" + c + "\""));
            var values = string.Join(",", columns.Select(c => $"json_extract(value,'$.{c}')"));
            command.Parameters.Clear();
            command.CommandText = $"INSERT INTO {table} ({fields}) SELECT {values} FROM json_each($rows)";
            command.Parameters.AddWithValue("$rows", rows.ToJsonString());
            if (command.ExecuteNonQuery() != rows.Count) throw new InvalidDataException($"Incomplete TTC {table}.");
        }
        Insert("collections",new JsonArray(data["collection"]!.DeepClone()));
        foreach (var name in new[] { "cards", "layers", "images", "packs" }) Insert(name,data[name]!.AsArray());
        tx.Commit();
    }

    internal static void Apply(JsonObject catalog, Settings s)
    {
        s.Validate();
        var collection = catalog["collection"]!;
        var rarity = JsonNode.Parse(collection["rarities"]!.GetValue<string>())!.AsArray();
        // The shared 3D template uses the lowest price. The permanent text layer supplies each difference.
        int floor = s.Prices.Min() * s.PrestigeMultiplier;
        for (var i=0; i<7; i++)
        {
            rarity[i]!["weight"] = s.Rarities[i];
            rarity[i]!["price"] = i == 6 ? floor : s.Prices[i];
        }
        collection["rarities"] = rarity.ToJsonString();
        collection["foil_chance"] = s.Foils[3];
        collection["description"] = "Tushonka Trading Cards. 300 cards in 20 series, each in Tactical 2D and Prestige 3D.";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(Digest + JsonSerializer.Serialize(s)));
        collection["updated_at"] = BitConverter.ToUInt32(hash,0) + 1800000000000L;
        foreach (var pack in catalog["packs"]!.AsArray())
        {
            var option = s.Packs[Array.IndexOf(Settings.PackIds,pack!["id"]!.GetValue<string>())];
            pack["price"] = option.Price;
            pack["purchasable"] = option.ForSale ? 1 : 0;
            pack["loot_percent"] = option.Chance;
        }
        var cards = catalog["cards"]!.AsArray();
        var baseValues = cards.Where(c=>c!["type"]!.GetValue<string>()=="2d").ToDictionary(
            c=>c!["id_key"]!.GetValue<string>(), c=>s.Prices[Array.IndexOf(Settings.Tiers,c!["rarity"]!.GetValue<string>())]);
        var prestige = cards.Where(c=>c!["type"]!.GetValue<string>()=="3d").ToDictionary(
            c=>c!["id"]!.GetValue<string>(), c=>baseValues[c!["id_key"]!.GetValue<string>()[..^".prestige3d".Length]] * s.PrestigeMultiplier);
        var chances = new Dictionary<string,double>
        {
            ["01"]=100-s.Finishes.Sum(), ["03"]=100-s.Art.Sum(), ["04"]=s.Art[0], ["05"]=s.Art[1],
            ["06"]=s.Stickers.Sum(), ["07"]=s.Stickers[0], ["08"]=s.Stickers[1], ["09"]=s.Stickers[2],
            ["18"]=s.Finishes[0], ["20"]=s.Finishes[1], ["19"]=s.Finishes[2],
            ["23"]=s.Picture.Sum(), ["28"]=s.Picture[0], ["24"]=s.Picture[1], ["25"]=s.Picture[2]
        };
        foreach (var layer in catalog["layers"]!.AsArray())
        {
            var key = layer!["key"]!.GetValue<string>();
            if (!key.StartsWith("card:front_",StringComparison.Ordinal)) continue;
            var slot = key[^2..];
            // DaCard normalizes child weights inside each variant group.
            if (chances.TryGetValue(slot,out var chance)) layer["chance"] = Math.Clamp(Math.Round(chance,3),0,100);
            if (slot=="15") layer["foil_chance"] = s.Foils[0];
            if (slot=="27") layer["foil_chance"] = s.Foils[1];
            if (slot is "07" or "08" or "09") layer["foil_chance"] = s.Foils[2];
            if (!prestige.TryGetValue(layer["owner_id"]!.GetValue<string>(),out var price)) continue;
            if (slot=="15") layer["price"] = price-floor;
            if (slot is "07" or "08" or "09") layer["price"] = price * (slot=="07" ? .25 : slot=="08" ? .5 : 1);
        }
    }
}
