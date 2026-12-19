using System.Reflection;
using DaCard.Server;
using Microsoft.Extensions.DependencyInjection;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Generators.Loot;
using SPTarkov.Server.Core.Helpers.Bot;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Config;

namespace Tushonka;

// Run after the regular loot, while SPT still has the bot's occupied grids in its cache.
internal sealed class ScavLoot(MethodInfo generator) : AbstractPatch("com.chazut.ttc." + generator.DeclaringType!.FullName)
{
    private static ScavRoll _roll = null!;
    private static Action<string> _error = null!;

    protected override MethodBase GetTargetMethod() => generator;

    internal static void Install(IServiceProvider services, RarityRoller cards, Settings options, Action<string> error)
    {
        _roll = ActivatorUtilities.CreateInstance<ScavRoll>(services, cards, options);
        _error = error;
        new ScavLoot(typeof(BotLootGenerator).GetMethod(nameof(BotLootGenerator.GenerateLoot))!).Enable();

        // APBS bypasses SPT's loot generator for enabled roles. Both paths use the same SPT grids.
        const string type = "ProgressiveBotSystem.Generators.CustomBotLootGenerator";
        var apbs = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(type)).FirstOrDefault(t => t != null);
        if (apbs == null) return;
        try
        {
            var method = apbs.GetMethod("GenerateLoot", [typeof(MongoId), typeof(MongoId), typeof(BotType),
                typeof(BotGenerationDetails), typeof(BotBaseInventory), typeof(int), typeof(int)]);
            if (method == null) throw new MissingMethodException(type, "GenerateLoot");
            new ScavLoot(method).Enable();
        }
        catch (Exception ex) { error($"[TTC] Could not enable Scav loot for Progressive Bot System. {ex.Message}"); }
    }

    [PatchPostfix]
    public static void Postfix(MongoId botId, BotGenerationDetails botGenerationDetails, BotBaseInventory botInventory)
    {
        try { _roll.TryPlace(botId, botGenerationDetails, botInventory, Random.Shared); }
        catch (Exception ex) { _error($"[TTC] Could not add Scav loot. {ex}"); }
    }
}

internal sealed class ScavRoll(BotGeneratorHelper helper, BotConfig bots, CardCopies copies, RarityRoller cards, Settings settings)
{
    private static readonly EquipmentSlots[] Priority = [EquipmentSlots.Pockets, EquipmentSlots.TacticalVest, EquipmentSlots.Backpack];

    internal void TryPlace(MongoId botId, BotGenerationDetails bot, BotBaseInventory inventory, Random random)
    {
        if (bot.IsPmc || bot.IsPlayerScav || bot.EventRole != null ||
            bot.RoleLowercase is not ("assault" or "marksman") || bots.DisableLootOnBotTypes.Contains(bot.RoleLowercase))
            return;

        // A single draw per bot, even when a mod gives the Scav extra pocket slots.
        var roll = random.NextDouble() * 100;
        if (roll >= settings.ScavDrops[0] + settings.ScavDrops[1]) return;

        Item item;
        if (roll < settings.ScavDrops[0])
        {
            if (cards.Pick(random) is not { } id) return;
            item = copies.NewCopy(id, foundInRaid: true);
        }
        else
        {
            double pick = random.NextDouble() * 100;
            int i = 0;
            while (i < settings.ScavPackMix.Length - 1 && (pick -= settings.ScavPackMix[i]) >= 0) i++;
            item = new Item
            {
                Id = new MongoId(), Template = new MongoId(Settings.PackIds[i]),
                Upd = new Upd { SpawnedInSession = true, StackObjectsCount = 1 }
            };
        }

        // Keep the same copy across attempts. SPT checks filters, grid size and remaining room.
        foreach (var slot in Priority)
        {
            if (helper.AddItemWithChildrenToEquipmentSlot(botId, [slot], item.Id, item.Template, [item], inventory)
                == ItemAddedResult.SUCCESS) return;
        }
    }
}
