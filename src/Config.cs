using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tushonka;

internal record Pack(double Chance, int Price, bool ForSale);

internal sealed record Settings
{
    public double Loose { get; init; } = 9.148;
    // One roll per AI Scav (loose card, any booster). Pack shares follow PackIds order.
    public double[] ScavDrops { get; init; } = [7, 3];
    public double[] ScavPackMix { get; init; } = [65, 25, 7, 2, 1];
    public bool[] Containers { get; init; } = [true, true, true, true, true, true, true];
    public double[] Rarities { get; init; } = [50, 29, 10, 5, 3, 2, 1];
    public int[] Prices { get; init; } = [5000, 15000, 40000, 100000, 250000, 500000];
    public int PrestigeMultiplier { get; init; } = 10;
    public double[] Art { get; init; } = [10, 10];
    public double[] Finishes { get; init; } = [10, 6, 4];
    public double[] Stickers { get; init; } = [10, 6, 4];
    public double[] Picture { get; init; } = [10, 6, 4];
    public double[] Foils { get; init; } = [10, 10, 10, 10];
    public Pack[] Packs { get; init; } =
    [
        new(1.479, 130000, true), new(0.591, 205000, true), new(0.148, 400000, false),
        new(0.049, 720000, false), new(0.020, 1050000, false)
    ];

    public static readonly string[] Bins =
    [
        "578f8778245977358849a9b5", "578f87b7245977356274f2cd", "578f87a3245977356274f2cb",
        "5909e4b686f7747f5b744fa4", "578f8782245977354405a1e3", "5d6d2b5486f774785c2ba8ea", "5d6d2bb386f774785b07a77a"
    ];
    public static readonly string[] Tiers = ["Common","Uncommon","Rare","Epic","Legendary","Secret","Prestige 3D"];
    public static readonly string[] PackIds =
    [
        "2cb686874dbe8036f02b9d59", "09d498eb45211bc77d28ac41", "d95bfb59c8d16520781aa12a",
        "76d479645b90fac8027ca059", "50b1ccb35829212fb23d555b"
    ];

    public void Validate()
    {
        static void Require(bool ok, string error)
        {
            if (!ok) throw new InvalidDataException(error);
        }
        static bool Percent(double x) => double.IsFinite(x) && x >= 0 && x <= 100 && Math.Abs(x - Math.Round(x,3)) < 1e-8;
        static void Group(double[]? a, int n, string label, bool independent = false)
        {
            Require(a?.Length == n && a.All(Percent), $"{label} needs {n} percentages with at most three decimals.");
            Require(independent || a!.Sum() <= 100.00000001, $"{label} cannot total more than 100%.");
        }
        Require(Percent(Loose), "Loose card chance must be between 0 and 100% with at most three decimals.");
        Require(Containers?.Length == Bins.Length, "Invalid container selection.");
        Group(ScavDrops,2,"Scav loot");
        Group(ScavPackMix,PackIds.Length,"Scav pack shares");
        Require(Math.Abs(ScavPackMix.Sum()-100)<1e-8, "Scav pack shares must total 100%.");
        Group(Rarities,7,"Rarities");
        Require(Math.Abs(Rarities.Sum()-100)<1e-8, "Rarity chances must total 100%.");
        Require(Rarities.Skip(4).Sum() > 0, "Keep at least one Legendary or higher rarity available for Classified packs.");
        Require(Prices?.Length == 6 && Prices.All(p=>p is >= 1 and <= 2000000), "Card values must be 1 to 2,000,000 roubles.");
        Require(PrestigeMultiplier is >= 1 and <= 20, "Prestige multiplier must be 1 to 20.");
        Require(Packs?.Length == 5 && Packs.All(p=>p != null && Percent(p.Chance) && p.Price is >= 1 and <= 50000000),
            "Check the five pack odds and values (1 to 50,000,000 roubles).");
        Group(Art,2,"Alternate art"); Group(Finishes,3,"Finishes"); Group(Stickers,3,"Stickers");
        Group(Picture,3,"Picture foils"); Group(Foils,4,"Independent foils",true);
    }
}

internal sealed class Config(string root)
{
    internal static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        NumberHandling = JsonNumberHandling.Strict, WriteIndented = true,
        RespectRequiredConstructorParameters = true
    };
    public string Root => root;
    private readonly string _file = Path.Combine(root,"settings.json");
    internal Func<double?> BuyRate { get; set; } = () => null;
    public Settings Active { get; private set; } = new();
    public Settings Saved { get; private set; } = new();
    private readonly object _gate = new();
    private int _revision;
    public string? Warning { get; private set; }

    public void Load()
    {
        if (!File.Exists(_file)) return;
        try
        {
            var loaded = JsonSerializer.Deserialize<Settings>(File.ReadAllText(_file),Json) ?? throw new InvalidDataException("Empty settings.");
            loaded.Validate();
            Active = Saved = loaded;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException or UnauthorizedAccessException)
        {
            Warning = $"Invalid settings.json. Running defaults. {ex.Message}";
        }
    }

    public object State()
    {
        lock (_gate) return new { buyRate = BuyRate(), active = Active, saved = Saved, defaults = new Settings(), revision = _revision, warning = Warning };
    }

    public object Save(int revision, Settings updated)
    {
        updated.Validate();
        lock (_gate)
        {
            if (_revision != revision) throw new InvalidOperationException("Settings have changed in another tab. Reload this page.");
            var tmp = _file + ".tmp";
            File.WriteAllText(tmp,JsonSerializer.Serialize(updated,Json));
            if (File.Exists(_file)) File.Copy(_file,_file+".bak",true);
            File.Move(tmp,_file,true);
            Saved = updated;
            _revision++;
            Warning = null;
            return State();
        }
    }
}
