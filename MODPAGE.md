## Tushonka Trading Cards {.tabset}

### Overview

**Killa fits in a Scav's pocket now.**

Collect **300 cards across 20 series** in SPT. Search fallen Scavs, open sealed boosters in your stash and fill your binder with **Tactical 2D** and **Prestige 3D** editions of the same cards. That's **600 editions** in all.

**Requires [DaCard 3.0.x](https://sp-mod.com/mod/3090/dacard).** DaCard now includes the fixes from my separate addon.

![Killa, the AK-74N and Factory Friday, followed by alternate art, foils, packs and a 3D card](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Teaser.gif)

I made **Tushonka Trading Cards** for the things we still talk about after a wipe. That first AK you brought home. The Scav who wiggled back. The expensive rifle you saved for a special occasion and never took out of your stash. That one's called **Gear Fear**.

#### Before you sell that duplicate

Turn the card in the light. The Killa in your binder might have the original art. The one in your hands could have a thermal portrait, a foil outline and an Inspection sticker stamped **BOSS / 026**. Even a Common can roll alternate art, a finish, a sticker and several foils together.

Visit **Geek** for your first binder and booster packs. If you host the server, you can adjust TTC's loot, prices and visual effects in the **WebUI**.

### Install

#### Before you start

Choose **SPT 4.1.5 or later in the 4.1 series** or **SPT 5.0.x**. Keep the two installations and their databases separate.

1. Back up your profile and DaCard data. Close the game and server.
2. Install **[DaCard 3.0.x](https://sp-mod.com/mod/3090/dacard)** for your SPT version on the server and every client. It includes DaCard Fixes. Remove the old `BepInEx/plugins/DaCardFixes` and `SPT_Runtime/user/mods/DaCardFixes` folders if present. Keep `Guro-DaCard/data`.
3. Extract TTC into the **server's SPT folder** containing `SPT_Runtime`. Merge the folders. Keep TTC on the same drive as DaCard.
4. Check for `[TTC] 600 editions, 5 packs` at server startup. Visit Geek for a binder. TTC loads automatically, so you can skip the Dashboard import.

**Fika on SPT 5** — Install TTC once on the shared server. Use the [updated DaCard 3.0.0 build](https://github.com/Chazut/DaCard/releases/tag/3.0.0) on every client, including the host or headless client. Cards taken from bots and other players keep their artwork, stickers and foil effects.

- **Fresh install** — download the full ZIP for [SPT 4.1](https://ttc-download.chazut.workers.dev/TTC-5.0.0-SPT-4.1.zip) or [SPT 5.0](https://ttc-download.chazut.workers.dev/TTC-5.0.0-SPT-5.0.zip). Each includes all the artwork and the server mod.
- **Already have the TTC 4.0.0 or 5.0.0 artwork?** Use the [SPT 4.1 server update](https://github.com/Chazut/TushonkaTradingCards/releases/download/5.0.0/TTC-5.0.0-Server-SPT-4.1.zip) or [SPT 5.0 server update](https://github.com/Chazut/TushonkaTradingCards/releases/download/5.0.0/TTC-5.0.0-Server-SPT-5.0.zip). Keep your catalog, artwork and settings.

Old standalone TTC 3.x items and quests do not transfer.

#### Having trouble?

- **No TTC message?** Look for `SPT_Runtime/user/mods/Chazut-TTC/Tushonka.Server.dll`. The `cards` folder and `catalog.json` belong beside it. Keep DaCard and TTC on the same drive.
- **Missing textures or a catalog error?** Extract the entire ZIP again with the server stopped. Keep the DLL, catalog and images from the same release.
- **Hosting for friends?** TTC goes on the server. Everyone needs the DaCard client plugin.

### Loot & packs

#### Where should I look?

**Jackets, drawers, duffle bags, safes, ground caches, buried barrel caches and Dead Scavs** can all hold TTC loot. Dead Scavs here means the bodies already on the map.

By default, each eligible container has a **9.148% chance of a loose card** and a **2.274% chance of at least one booster**. The server rolls for the loose card and each of the five packs separately, so you can find both together. With room for loot, **11.214% of eligible containers** yield at least one TTC item.

**Regular AI Scavs and Scav snipers** get one roll when the server generates their gear. Each can carry a loose card (7%), a booster (3%) or neither (90%). Check **pockets → rig → backpack**. Each drop needs one free 1×1 slot. A full inventory keeps its existing loot.

#### Which booster should I open?

![Field, Supply, Elite, Black Ops and Classified packs rotating with their card counts and minimum rarities](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Boosters.gif)

| Pack | Cards | Minimum rarity | Chance of 3D in the pack |
| --- | ---: | --- | ---: |
| Field | 3 | Common | 2.97% |
| Supply | 5 | Common | 4.90% |
| Elite | 3 | Rare | 13.62% |
| Black Ops | 3 | Epic | 24.87% |
| Classified | 3 | Legendary | 42.13% |

**Supply** gives you the most cards. **Classified** gives you the best chance at Prestige. Each of its three cards draws from Legendary, Secret and Prestige only. That's a 1 in 6 chance per card, or **42.13% for at least one** across the pack.

| Pack | Container roll | Share of Scav packs | Base price |
| --- | ---: | ---: | ---: |
| Field | 1.479% | 65% | 130,000 ₽ |
| Supply | 0.591% | 25% | 205,000 ₽ |
| Elite | 0.148% | 7% | 400,000 ₽ |
| Black Ops | 0.049% | 2% | 720,000 ₽ |
| Classified | 0.020% | 1% | 1,050,000 ₽ |

All five drop in raid. **Geek sells Field and Supply** by default. The other prices are reference values. The Scav percentages split the 3% booster roll.

**Stash full?** Make room for three cards, or five for Supply. If the cards won't fit, the pack stays sealed. Cards inherit the pack's Found in Raid status. Duplicates are possible.

### Card art

#### One card, three illustrations

![Three illustrations each for the AK-74N, Factory Friday and Lightkeeper's Island Jetty](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Alternate-Art.gif)

Look at the AK-74N. The same rifle can turn up on a battered workbench, on an **Arsenal Blueprint** or in a **Wartime Print**. Every series has its own pair of alternate styles. The little label on the art tells you which one you pulled.

For each **Tactical 2D** copy, the original art has an **80%** chance. Each alternate has a **10%** chance and adds **50%** of the card's base value.

The finish rolls separately. A blueprint can come in Brushed Steel, too.

| Finish | Chance | Effect | Value bonus |
| --- | ---: | --- | ---: |
| Standard | 80% | Original surface | — |
| Spot Varnish | 10% | Light catches selected details | +25% |
| Series finish | 6% | Changes with the series | +50% |
| Rarity Glow | 4% | A halo, glowing dust and lit corners in the rarity color | +100% |

#### What makes a Prestige card different?

![Card 237, Killa and Tagilla, tilted side by side in Tactical 2D and Prestige 3D](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Prestige-3D.gif)

Watch the brothers on the right as the card turns. DaCard uses a depth map to move Killa and Tagilla against the Factory windows.

All **300 Prestige 3D editions** use the original illustration in a taller frame. They can roll stickers and foils. Alternate art and special finishes are exclusive to Tactical 2D.

### Foils & stickers

#### Where does the light catch?

![Knight showing the Detail, Outline and Full Subject foils at 10%, 6% and 4%](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Foils.gif)

On a Tactical card, **Detail** picks out highlights (10%), **Outline** traces the subject (6%) and **Full Subject** covers it (4%). A picture gets one of those effects or stays plain (80%). On a Prestige card, the whole picture has a **10%** chance to go holographic.

On both editions, each area below has its own **10% chance** of a foil.

- The lettering, including the card number
- The topographic lines and extraction route
- The sticker, if present

Each foil roll that succeeds picks one of **12 patterns** at random. Tilt the card slowly. Sometimes the only foil is on the lettering.

#### Whose number is on the sticker?

![Archive on PACA Soft Armor, Inspection on Killa and a silver TTC Monogram on Prestige Fence](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-Stickers.gif)

**One card in five** gets a sticker. Its number identifies the card in the collection. Killa's always reads **026**, even if he's the first one you find. Each series has its own emblem, and Prestige stickers are silver with a **3D** mark.

| Sticker | Chance per copy | Value bonus |
| --- | ---: | ---: |
| Archive | 10% | +25% |
| Inspection | 6% | +50% |
| TTC Monogram | 4% | +100% |

Across both editions there are **1,800 sticker designs**. Counting art, finish, sticker and foil placement gives each Tactical card **1,344 combinations** and its Prestige edition **56**, before counting foil patterns. With the default settings, about **one in three Tactical cards** has the original art and no bonuses.

### Odds & value

#### Keep it or sell it?

**Geek buys your spare cards.** TTC cards can't be listed on the flea market. Check Geek's trade screen for the actual offer.

These are the default odds for **a loose card or a single draw from Field or Supply**. The last column shows what a plain copy would sell for at the **63%** buy rate on my SPT 4.1.6 test server.

| Rarity | Cards | Draw chance | Base value | Example offer |
| --- | ---: | ---: | ---: | ---: |
| Common | 42 | 50% | 5,000 ₽ | 3,150 ₽ |
| Uncommon | 82 | 29% | 15,000 ₽ | 9,450 ₽ |
| Rare | 79 | 10% | 40,000 ₽ | 25,200 ₽ |
| Epic | 45 | 5% | 100,000 ₽ | 63,000 ₽ |
| Legendary | 30 | 3% | 250,000 ₽ | 157,500 ₽ |
| Secret | 22 | 2% | 500,000 ₽ | 315,000 ₽ |
| Prestige 3D | 300 | 1% | 50,000–5,000,000 ₽ | 31,500–3,150,000 ₽ |

**Why the range?** Prestige starts at **10× the base value of the matching Tactical card**. The AK-74N goes from 5,000 ₽ to 50,000 ₽. A Secret goes from 500,000 ₽ to 5 million ₽.

**Looking for one specific Prestige?** All 300 are equally likely once you roll 3D. That's one chance in 30,000 per unrestricted draw.

#### Why does Geek offer 6,300 ₽ for two different Commons?

- **First copy.** A TTC Monogram doubles the 5,000 ₽ base.
- **Second copy.** Alternate art adds 2,500 ₽ and an Inspection sticker adds another 2,500 ₽.

Both reach 10,000 ₽ before foils. At 63%, Geek offers 6,300 ₽ for either.

DaCard calculates the foil premium from the share of eligible visible layers that rolled foil. On a Prestige card, the foil bonus uses DaCard's shared Prestige value. Ordinary reflections on armor or a rifle can appear on a plain card, too. Trader settings and other mods can change the final payout.

### WebUI

#### Want more cards in raid?

With the server running, open **`http://127.0.0.1:17864`** on the computer hosting SPT. You can play with the defaults without opening this page.

![TTC WebUI with seven container types, booster rates and separate Scav loot settings](https://raw.githubusercontent.com/Chazut/TushonkaTradingCards/media/4.0.0/TTC-WebUI-loot.png)

| What you want to change | Where to go |
| --- | --- |
| Find more loose cards or choose which containers count | Raid loot |
| Change Scav drops or which packs they carry | Raid loot → Scav loot |
| Adjust pack prices, container drops or Geek's stock | Booster packs |
| Tune the seven rarities, card values or Prestige multiplier | Rarity & value |
| Adjust alternate art and surface finishes | Art & finishes |
| Change the picture, lettering, map or sticker rolls | Foils & stickers |

TTC keeps existing settings when you update. To adopt just these drop rates, enter the loose card chance under **Raid loot** and the five pack chances under **Booster packs**. **Restore all defaults** resets every section, including prices and visual effects.

Click **Save changes**, restart the SPT server and reconnect. If the page won't open, check the address printed in the server console.

#### Why is TTC a server mod?

I wanted you to be able to double your chance of finding TTC cards without touching your other DaCard collections. The server mod gives TTC separate loot rolls, adds Scav drops and loads the collection automatically. DaCard handles card inspection, binders, trading and opening packs.

### Series

**20 series, 15 cards each.** Use the number printed on your card to find the series, its two alternate styles and its 6% finish.

| Numbers | Series | Alternate styles | Finish |
| --- | --- | --- | --- |
| 001–015 | Iconic Weapons | Arsenal Blueprint / Wartime Print | Brushed Steel |
| 016–030 | Bosses & Mini-Bosses | Thermal Hunt / Ink & Ash | Battle Scarred |
| 031–045 | Bugged Reality | Signal Lost / Crash Comic | Shattered Screen |
| 046–060 | Community Memes & Traditions | Raid Graffiti / Disposable Flash | Bootleg Sticker |
| 061–075 | Factions & PMC | Classified Dossier / Recruitment Poster | Field Patch |
| 076–090 | Hideout | Maintenance Manual / Neon Shelter | Workshop Wear |
| 091–105 | Iconic Locations | Lost Postcard / Field Watercolor | Survey Etching |
| 106–120 | Legends of Scav Life | Scav Folklore / Contraband Collage | Packing Tape |
| 121–135 | Legends of the Wipe | Raid Noir / Last Light Oil | Wipe Relic |
| 136–150 | Many Ways to Die | Witness Sketch / Hazard Print | Body Bag Zip |
| 151–165 | Memorable Quest Items | Darkroom Negative / Rouble Engraving | Trader's Seal |
| 166–180 | Gear Locker | Quartermaster Catalogue / Patrol Cam | Woven Patch |
| 181–195 | Patch Note Parodies | QA Photocopy / Working as Intended | Hotfix Overprint |
| 196–210 | Player Archetypes & Playstyles | Squad Caricature / Player Select | Callsign Pin |
| 211–225 | Raid Fails | Safety Last / Raid Diorama | Grease Pencil |
| 226–240 | Seasonal Events | Event Broadcast / Paper Theatre | Event Ticket |
| 241–255 | Secret Artifacts | Forensic UV / Relic Glass | Custody Strip |
| 256–270 | SPT vs EFT | Split Screen / Big Box Art | Toggle Switch |
| 271–285 | Streamer Moments | Streamer POV / Chat Goes Wild | On Air |
| 286–300 | Traders & Quests | Merchant's Tarot / Night Market | Quest Complete |

### FAQ

#### Where's Kolya?

Geek handles TTC trading. I want to bring **Kolya** back with new barters and a questline that gives you a reason to keep specific cards. That's planned for a future update.

#### I already imported TTC through the Dashboard. Should I delete it?

You can leave it in place. TTC loads the bundled collection in memory while the server runs. Your old database stays intact. The TTC WebUI controls the active collection. Existing card IDs are preserved.

#### Does this work with Progressive Bot System?

Yes. TTC uses the same Scav loot settings with APBS. The extra roll applies to regular AI Scavs and Scav snipers. Player Scavs, PMCs, bosses and guards are excluded.

#### What should I keep when updating?

Back up your profile and keep `Chazut-TTC/settings.json`. Stop the server before replacing files. Removing a collection can cause DaCard to retire missing cards, packs and binders the next time the server starts.

#### Something looks wrong?

Leave a Forge comment with the card number, edition, DaCard version and a screenshot. For startup problems, include the TTC and DaCard log messages.

#### Credits

I used AI for the illustrations and coding assistance. I reviewed the cards individually, picked each series' styles and redid plenty of them. I now have very strong opinions about whether a suppressor is straight.

Thanks to [Guro](https://sp-mod.com/mod/3090/dacard) for DaCard and to everyone who shared a raid story that made it into the collection.

[Chazut](https://sp-mod.com/user/53567/chazut) · [Source code](https://github.com/Chazut/TushonkaTradingCards) · [MIT license](https://github.com/Chazut/TushonkaTradingCards/blob/main/LICENSE) · [Buy me a coffee](https://ko-fi.com/chazut)
