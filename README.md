# Tushonka Trading Cards

**[Download TTC 4.0.0 (ZIP, 3.58 GB)](https://ttc-download.chazut.workers.dev/TTC-4.0.0.zip)** · [Installation](#installation) · [Gallery](#gallery) · [Server settings](#server-settings) · [Build from source](#build-from-source)

Tushonka Trading Cards adds **300 collectible cards in 20 series** to SPT. Find a loose card in a jacket, pull a booster out of a Scav's rig or pick up a pack from Geek. Fill your DaCard binder with **Tactical 2D** and **Prestige 3D** editions of everything from the AK-74N to the moment your squad learned about insurance fraud.

<p align="center">
  <img src="https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Teaser.gif" width="512" alt="TTC in motion, from Killa's alternate artwork to a Prestige 3D pull">
</p>

## Installation

| Component | Where it goes |
| --- | --- |
| [DaCard 2.1.0](https://sp-mod.com/mod/3090/dacard) by Guro | Required on the SPT server and every game client |
| [DaCard Fixes](https://github.com/Chazut/DaCardFixes/releases/tag/1.0.0) | Server fix required on **SPT 4.1.7**. The optional client plugin reduces the recurring stutter after inspecting cards. |
| [TTC 4.0.0](https://ttc-download.chazut.workers.dev/TTC-4.0.0.zip) | Server only. The ZIP contains the mod, the card catalog and the artwork. |

TTC targets **SPT 4.1.5 through the rest of the 4.1 series**. Server tests used SPT 4.1.6.

1. Back up your profile. Stop SPT and install the dependencies above.
2. Extract `TTC-4.0.0.zip` into the SPT folder containing `SPT_Runtime`. Install TTC and DaCard on the same drive.
3. Check that `SPT_Runtime/user/mods/Chazut-TTC/` contains `Tushonka.Server.dll`, `catalog.json` and the `cards` folder.
4. Start the server and look for `[TTC] 600 editions, 5 packs` in the console. Launch the game and visit Geek for a binder.

TTC loads automatically. **Skip the DaCard Dashboard import.** GitHub's generated source archives omit the playable card assets.

**Upgrading from TTC 3.x?** Back up your profile before removing the old standalone mod. Version 4.0.0 doesn't convert those items or quests. Geek handles trades while Kolya's new barters and questline are in planning.

## Gallery

**Tilt the cards.** On the left, the illustration stays flat. On the right, Killa and Tagilla shift against the Factory windows as DaCard renders the depth map.

![Card 237, Killa and Tagilla, tilted side by side in Tactical 2D and Prestige 3D](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Prestige-3D.gif)

Prestige 3D has a **1% chance per unrestricted draw**. Each Prestige starts at **10× the base value** of the matching Tactical card. Both editions can roll foils and numbered stickers.

<details>
<summary><strong>Alternate art and finishes</strong> · Three illustrations per Tactical card</summary>

![Three illustrations each for the AK-74N, Factory Friday and Lightkeeper's Island Jetty](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Alternate-Art.gif)

Each series brings two alternate styles and its own finish. On a Tactical copy the art roll is 80% original and 10% for each alternate. The finish rolls separately, with a 10% chance of Spot Varnish, 6% for the series finish and 4% for Rarity Glow.

</details>

<details>
<summary><strong>Foils</strong> · Detail, Outline and Full Subject</summary>

![Knight showing the Detail, Outline and Full Subject foils at 10%, 6% and 4%](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Foils.gif)

Tactical artwork rolls a single foil effect or stays plain. Prestige artwork has a 10% chance of a full-image foil. Both editions get independent 10% rolls for lettering, topographic lines and the sticker when present.

</details>

<details>
<summary><strong>Stickers</strong> · 1,800 designs across both editions</summary>

![Archive on PACA Soft Armor, Inspection on Killa and a silver TTC Monogram on Prestige Fence](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Stickers.gif)

One in five copies has a sticker. Archive, Inspection and TTC Monogram add 25%, 50% and 100% of the card's base value respectively. The number belongs to the card, and Prestige gets a silver 3D mark.

</details>

## Where to find cards

- **Containers.** Check jackets, drawers, duffle bags, safes, ground caches, buried barrel caches and static Dead Scavs. Each has a **9.148%** chance of a loose card and a **2.274%** chance of at least one booster by default. These rolls can overlap. With space, **11.214%** of eligible containers yield at least one TTC item.
- **Scavs.** A regular AI Scav or Scav sniper has one roll for a loose card (7%), a booster (3%) or neither (90%). TTC tries pockets, tactical rig and backpack in order. It needs one free 1×1 slot and leaves existing loot in place.
- **Geek.** Buy the binder, Field Packs and Supply Packs here. Sell spare cards to Geek and check his offer before trading. TTC cards are excluded from the flea market.

![Field, Supply, Elite, Black Ops and Classified packs rotating with their card counts and minimum rarities](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Boosters.gif)

| Booster | Cards | Minimum rarity per draw | Container chance | At least one Prestige |
| --- | ---: | --- | ---: | ---: |
| Field | 3 | Common | 1.479% | 2.97% |
| Supply | 5 | Common | 0.591% | 4.90% |
| Elite | 3 | Rare | 0.148% | 13.62% |
| Black Ops | 3 | Epic | 0.049% | 24.87% |
| Classified | 3 | Legendary | 0.020% | 42.13% |

These are the defaults. The [collector's guide](MODPAGE.md) lists all 20 series, the seven rarity weights, Scav pack shares and example resale prices.

## Server settings

Open [the TTC WebUI](http://127.0.0.1:17864) **on the computer running the SPT server**. Change the containers you want to search, tune the Scav and pack rolls, adjust prices or make your favorite finish more common.

![TTC WebUI with seven container types, booster rates and separate Scav loot settings](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-WebUI-loot.png)

TTC keeps existing settings when you update. To adopt just these drop rates, enter the loose card chance under **Raid loot** and the five pack chances under **Booster packs**. **Restore all defaults** resets every section, including prices and visual effects.

Choose **Save changes**, restart the server and reconnect. TTC stores your choices in `settings.json` beside the DLL. Subsequent saves keep the previous file as `settings.json.bak`. Invalid settings trigger a warning and defaults for that session.

If the port is occupied, set the server process environment variable `TTC_PORT` to an available port from 1024 to 65535 before launch. The console prints the active address. The WebUI binds to IPv4 loopback.

<details>
<summary><strong>How TTC works with DaCard and other mods</strong></summary>

TTC takes a copy of DaCard's SQLite metadata in memory after schema initialization and before item registration. It replaces only the TTC collection in that copy. Assets are read from the TTC directory. An earlier Dashboard import with the same collection ID can stay installed. TTC keeps the card, layer, pack and foil IDs. Dashboard edits stay in the original database.

TTC separates its loose card and pack rolls from the global DaCard pool. It reuses DaCard's placement routine. Other collections can still compete for available slots. DaCard handles rendering, pack opening, the ledger and Geek. WebUI resale estimates use Geek's server-side buying coefficient.

The vanilla Scav loot hook and the optional Progressive Bot System (APBS) hook use the same inventory checks and settings. The `scavDrops` pair controls the card and booster chances. The five `scavPackMix` percentages split booster outcomes and must add up to 100%.

</details>

### Updates and removal

Back up profiles and stop the server. Keep `settings.json` when updating. To uninstall, move the `Chazut-TTC` folder out of `SPT_Runtime/user/mods`. A previous Dashboard import will become visible again. If the collection disappears entirely, DaCard's retired-item cleanup can affect existing cards, packs and binders at the next startup.

## Build from source

### SPT 5.0

Install the matching SPT 5 builds of DaCard 2.1.0 and DaCard Fixes first. Compile against the target installation.

```powershell
dotnet build TTC.Server.csproj -c Release -p:SPTVersion=5.0 -p:GameRoot="D:\Games\SPT5"
```

Use `bin/5.0/Release/net10.0/Tushonka.Server.dll` with the TTC 4.0.0 catalog, cards, pack images, licenses and settings. The existing download above contains the 4.1 server DLL. Keep the SPT 5 database separate. Only enable `IsolatedProbe` on a disposable server.

### SPT 4.1

Use the **.NET 10 SDK**, a local SPT 4.1 installation and DaCard 2.1.0. Run this from the repository root in PowerShell.

```powershell
dotnet build TTC.Server.csproj -c Release -p:RuntimeDir="C:\Games\SPT-4.1\SPT_Runtime"
```

For a code change, copy `bin/Release/net10.0/Tushonka.Server.dll` into an extracted TTC release. The game assemblies, DaCard binaries, profiles and full-resolution card assets stay outside this repository's main branch.

To package a staged folder containing the release assets, DLL and Barlow license, run the following command. The packager adds the MIT notice from this repository.

```powershell
python tools/package.py .\stage\Chazut-TTC .\artifacts\TTC-4.0.0.zip
```

The optional authoring tool `tools/stage.py` extracts the approved legacy artwork export. A new catalog requires updating its pinned digest in both the loader and the packaging script.

### Testing

Use an isolated SPT copy without live profiles.

- Run `python tests/verify.py PATH_TO_CHAZUT_TTC PORT` to verify the default catalog, texture routes and Prestige prices against the test server.
- Run `node tests/ui.cjs` with Playwright available and `CHROME` pointing to Chrome. Use `--save` only on a test instance. It saves an alternate configuration for restart tests.
- Add `-p:IsolatedProbe=true -o artifacts/probe` to the build command to test DaCard draws, packs, containers, Scav loot and full inventories. The probe writes `ttc-probe.txt` under the test server's working directory. Never ship this build.

## Credits and license

Created by [Chazut](https://sp-mod.com/user/53567/chazut) with AI-assisted illustrations and development. Thanks to Guro for [DaCard](https://sp-mod.com/mod/3090/dacard) and to the SPT community for the stories behind the cards.

TTC is distributed under the [MIT License](LICENSE). Copyright (c) 2026 Chazut. The release includes `LICENSE.txt` beside the server DLL. Barlow retains its SIL Open Font License 1.1 in `Barlow-OFL.txt`. DaCard retains its own license.
