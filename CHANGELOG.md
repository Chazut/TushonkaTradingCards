# Tushonka Trading Cards 5.0.0 | Bring your collection to SPT 5

TTC now supports **SPT 4.1 and 5.0** from one codebase. Hunt down all 300 cards in Tactical 2D and Prestige 3D, open five types of boosters and tune your loot chances in the WebUI.

- On SPT 4.1 and 5.0 with Fika, the updated DaCard client keeps the edition, layers and foils on cards carried by bots and players. Update all clients, including the headless host.
- The server DLL now declares version 5.0.0 directly so Forge can read it without running the mod.
- Both builds use **DaCard 3.0.x**, which includes the Fence startup fix and the client fix for recurring stutters after inspecting cards.
- The WebUI shows the versions of TTC and DaCard your server actually loaded.
- The collection and loot defaults carry over from TTC 4.0.0. Returning players can reuse the artwork and keep their settings.

# 4.0.0 — Build your collection, set your own odds

- Load all 300 Tactical and 300 Prestige editions, the binder and five booster packs at server startup.
- Configure TTC separately through a local WebUI, including container filters, rarity chances, pack sales, values, art, finishes, foils and stickers.
- Each eligible container now has a 9.148% chance of a loose card and a 2.274% chance of at least one booster. Existing server settings are preserved.
- Tactical 2D illustrations roll 10% Detail, 6% Outline and 4% Full Subject by default. The other 80% stay plain.
- Regular AI Scavs and Scav snipers can carry one loose TTC card (7%) or one sealed booster (3%). TTC tries pockets, tactical rig and backpack in order, preserving existing loot.
- Adjust both drop chances and the split between all five packs under **Raid loot → Scav loot**, independently of containers. Scav drops also work with Progressive Bot System (APBS).
- Preserve IDs from the existing TTC collection and keep Dashboard edits in their original database.
- Require DaCard 2.1.0. Geek handles trading in this release. Kolya and his quests are planned for later.
