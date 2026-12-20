using System.Text.Json;
using DaCard.Server;
using DaCard.Server.Storage;
using SPTarkov.Server.Core.Generators.Loot;
using SPTarkov.Server.Core.Helpers.Bot;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Services.Bot;

namespace Tushonka;

// Real SPT grid allocation and DaCard copies, with no player profile or active raid.
internal sealed class ScavProbe(BotInventoryContainerService grids, BotGeneratorHelper helper, BotConfig bots,
    CardCopies copies, CardIndex index, BotLootGenerator loot, BotHelper templates, IServiceProvider services)
{
    private static void Check(bool ok, string step)
    {
        if (!ok) throw new InvalidDataException("Scav probe failed at " + step);
    }

    private static readonly (EquipmentSlots Slot, string Template)[] Gear =
    [
        (EquipmentSlots.Pockets, "557ffd194bdc2d28148b457f"),
        (EquipmentSlots.TacticalVest, "572b7adb24597762ae139821"),
        (EquipmentSlots.Backpack, "56e33680d2720be2748b4576")
    ];

    private BotBaseInventory Equip(MongoId botId, int count = 3, int full = 0)
    {
        var inv = new BotBaseInventory { Items = [], Equipment = new MongoId() };
        for (int i = 0; i < count; i++)
        {
            var (slot, tpl) = Gear[i];
            var gear = new Item { Id = new MongoId(), Template = new MongoId(tpl), SlotId = slot.ToString(), ParentId = inv.Equipment.ToString() };
            inv.Items.Add(gear);
            grids.AddEmptyContainerToBot(botId, slot, gear);
            if (i >= full) continue;
            int before = inv.Items.Count;
            for (int j = 0; j < 80; j++)
            {
                var filler = new Item { Id = new MongoId(), Template = new MongoId("544fb25a4bdc2dfb738b4567") };
                if (helper.AddItemWithChildrenToEquipmentSlot(botId,[slot],filler.Id,filler.Template,[filler],inv) != ItemAddedResult.SUCCESS) break;
            }
            Check(inv.Items.Count > before, "fill " + slot);
        }
        return inv;
    }

    internal void Run(RarityRoller pool, List<string> report)
    {
        var defaults = new Settings();
        var legacy = JsonSerializer.Deserialize<Settings>("""{"loose":4.25}""", Config.Json)!;
        legacy.Validate();
        Check(legacy.Loose == 4.25 && legacy.ScavDrops.SequenceEqual(new double[]{7,3}), "legacy settings");
        foreach (var bad in new[] { defaults with { ScavDrops = [99,2] }, defaults with { ScavDrops = [-1,1] },
                     defaults with { ScavPackMix = [1,2,3,4,5] }, defaults with { ScavDrops = [1] } })
        {
            try { bad.Validate(); throw new Exception("Invalid Scav configuration accepted"); }
            catch (InvalidDataException) { }
        }
        ScavRoll Roller(Settings s) => new(helper,bots,copies,pool,s);
        var card = Roller(defaults with { ScavDrops = [100,0] });
        var pack = Roller(defaults with { ScavDrops = [0,100], ScavPackMix = [0,0,0,0,100] });
        var rng = new Random(2486);
        var scav = new BotGenerationDetails { Role = "assault", RoleLowercase = "assault", Side = "Savage", BotLevel = 12 };
        var sniper = scav with { Role = "marksman", RoleLowercase = "marksman" };
        var id = new MongoId();
        try
        {
            var clean = Equip(id);
            foreach (var excluded in new[] { scav with { IsPmc = true }, scav with { IsPlayerScav = true },
                         scav with { RoleLowercase = "bosskilla" }, scav with { RoleLowercase = "pmcbot" },
                         scav with { EventRole = "peacefullZryachiyEvent" } })
                card.TryPlace(id,excluded,clean,rng);
            Roller(defaults with { ScavDrops = [0,0] }).TryPlace(id,scav,clean,rng);
            Check(clean.Items!.Count == 3, "excluded bots and disabled drops");
            grids.ClearCache(id);
            foreach (var roller in new[] { card, pack })
            for (int full = 0; full <= 3; full++)
            {
                var inv = Equip(id,3,full);
                var before = inv.Items!.ToArray();
                roller.TryPlace(id,roller == card ? scav : sniper,inv,rng);
                Check(inv.Items!.Take(before.Length).SequenceEqual(before), "lost original loot");
                Check(inv.Items.Count == before.Length + (full < 3 ? 1 : 0), "inventory size");
                if (full < 3)
                {
                    var item = inv.Items.Last();
                    Check(item.ParentId == before.Single(x=>x.SlotId==Gear[full].Slot.ToString()).Id.ToString(), "slot order");
                    Check(item.Location is ItemLocation && item.Upd?.SpawnedInSession == true, "placement or FIR");
                    Check(roller == card ? CardCopies.Read(item) is { } stamp && index.Cards[stamp.Card].CollectionId == Catalog.Id
                        : item.Template.ToString() == Settings.PackIds[4], "stamped card or forced Classified pack");
                }
                grids.ClearCache(id);
            }
            var empty = Equip(id,0);
            card.TryPlace(id,scav,empty,rng);
            Check(empty.Items!.Count == 0,"absent containers");
            grids.ClearCache(id);
            report.Add("Scav defaults, validation, exclusions, pocket -> rig -> backpack, full and missing slots passed");

            var normal = Roller(defaults);
            var target = Equip(id,1);
            int[] counts = new int[6];
            for (int i = 0; i < 100000; i++)
            {
                normal.TryPlace(id,scav,target,rng);
                if (target.Items!.Count == 1) continue;
                Check(target.Items.Count == 2, "multiple drops");
                var found = target.Items.Last();
                int kind = Array.IndexOf(Settings.PackIds,found.Template.ToString()) + 1;
                Check(kind != 0 || CardCopies.Read(found) != null, "unstamped card");
                counts[kind]++;
                grids.ClearCache(id);
                target = Equip(id,1);
            }
            grids.ClearCache(id);
            report.Add("100000 Scav rolls (loose, then five pack types) " + string.Join(", ",counts));
            Check(Math.Abs(counts[0]-7000)<410 && Math.Abs(counts.Skip(1).Sum()-3000)<275 && counts.All(x=>x>0),"default chances");

            // Enter through SPT's patched method as well, with the original bot loot tables.
            if (MountCollection.Config.Active.ScavDrops.SequenceEqual(defaults.ScavDrops))
            {
                var session = new MongoId();
                var apbs = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a=>a.GetType("ProgressiveBotSystem.Generators.CustomBotLootGenerator")).FirstOrDefault(t=>t!=null);
                foreach (var source in apbs == null ? new[]{"SPT"} : new[]{"SPT","APBS"})
                foreach (var role in new[] { scav, sniper })
                {
                    var generator = source == "APBS" ? services.GetService(apbs!) : null;
                    Check(source == "SPT" || generator != null, "APBS generator");
                    var template = templates.GetBotTemplate(role.RoleLowercase)!;
                    int hits = 0;
                    for (int i = 0; i < 400; i++)
                    {
                        var inv = Equip(id);
                        if (generator == null) loot.GenerateLoot(id,session,template,role,inv);
                        else apbs!.GetMethod("GenerateLoot")!.Invoke(generator,[id,session,template,role,inv,role.BotLevel,1]);
                        var drops = inv.Items!.Where(x=>Settings.PackIds.Contains(x.Template.ToString()) || CardCopies.Read(x)!=null).ToList();
                        Check(drops.Count <= 1, "duplicate TTC drop");
                        hits += drops.Count;
                        grids.ClearCache(id);
                    }
                    report.Add($"{source} GenerateLoot {role.RoleLowercase} {hits}/400");
                    Check(hits > 0 && hits < 70, source + " loot hook " + role.RoleLowercase);
                }
            }
        }
        finally { grids.ClearCache(id); }
    }
}
