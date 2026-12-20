## Tushonka Trading Cards {.tabset}

### Overview

**You already have Killa in your binder. Then you pull the Thermal Hunt version with a foil outline and an inspection sticker stamped BOSS / 026. Which one are you keeping?**

**Tushonka Trading Cards (TTC)** is an SPT server mod that adds **300 cards across 20 series** and a **configuration WebUI**. It requires [DaCard 2.1.0 by Guro](https://sp-mod.com/mod/3090/dacard). Every card has a **Tactical 2D** edition and a **Prestige 3D** edition. That's **600 editions** to collect, plus five booster packs to hunt down.

[DaCard Fixes](https://github.com/Chazut/DaCardFixes) is **required on SPT 4.1.7** for DaCard 2.1.0 to load on the server. I also **recommend the client plugin** to reduce the stutters that can occur every five seconds after you inspect a card.

![TTC teaser showing alternate artwork, holographic foils, custom stickers, five boosters and Tagilla in 3D](media/TTC-Teaser.gif)

I rebuilt TTC around the things we remember after a wipe. Your first AK. The sound of a sledgehammer in Factory. The fully modded rifle you've been saving for a special occasion since February. That last one got its own card, **Gear Fear**.

Find loose cards and sealed packs in raid, open packs in your stash, and keep your favorites in a DaCard binder. Even a Common can roll alternate art, a special finish, a numbered sticker and several foils on the same copy.

#### Why a server mod instead of a collection addon?

A collection ZIP gave me the artwork and the card rolls. I also wanted you to be able to change how often you find TTC cards without changing every other collection you play with.

TTC now loads the cards and packs automatically when you start SPT. You can pick the containers, balance the odds and set prices in the **TTC WebUI**. DaCard still handles the cards, binders, inspection and pack opening.

**What's next?** I'd like to bring **Kolya** back soon, with more thought put into his trades and a proper questline that gives you a reason to hang on to certain cards. That's planned for a future update. For now, **Geek** is your trader.

### Install & WebUI

#### First installation

1. Install [DaCard 2.1.0 by Guro](https://sp-mod.com/mod/3090/dacard), including its server files and client plugin. TTC targets **SPT 4.1.5–4.1.x** and was tested on **4.1.6**.
2. On **SPT 4.1.7**, install the `SPT_Runtime` folder from [DaCard Fixes](https://github.com/Chazut/DaCardFixes) on the server to fix the Fence startup error. On all supported versions, I recommend installing its `BepInEx` folder on each client to reduce stutters.
3. With the server stopped, extract **Tushonka-Trading-Cards.zip** to the SPT game folder that contains `SPT_Runtime`.
4. Check for `SPT_Runtime/user/mods/Chazut-TTC/Tushonka.Server.dll` and the `cards` folder next to it.
5. Start SPT. Look for `[TTC] 600 editions, 5 packs` in the server console.

TTC registers the collection at startup. **No DaCard Dashboard import is needed.** The original TTC trader mod is not required.

#### Configure your server

With SPT running, open **`http://127.0.0.1:17864`** in a browser on the server computer. The server console prints the address. The WebUI is local to the host.

![TTC WebUI showing separate loot chances for static containers and AI Scavs](media/TTC-WebUI.png)

- **Raid loot** lets you select containers and set their loose card chance. Under **Scav loot**, you can set the chances of a loose card and a booster separately, then choose how often each pack appears on Scavs.
- **Booster packs** sets each pack's container drop rate, price and availability from Geek. See the chance of pulling at least one 3D card as you edit the rarity distribution.
- **Rarity & value** adjusts the seven rarity chances, six 2D base prices and the Prestige multiplier.
- **Art & finishes** and **Foils & stickers** control how often the individual bonuses appear.

Choose **Save changes**, restart the SPT server and reconnect the game. Your choices are saved in `Chazut-TTC/settings.json`. The previous settings are backed up when you save again. **Restore all defaults** lets you review the defaults before saving.

#### Already imported TTC?

Keep the existing collection in place. The server loads the bundled TTC catalog into memory in place of the older copy. It preserves the card and foil IDs, leaves the original database alone and doesn't reroll existing copies. Any edits you made to the old TTC collection in the Dashboard stay in that database. The WebUI controls the active version.

Back up your profile before removing TTC. If no other copy of the collection is available, DaCard's retired-item rules can affect cards, packs and binders on the next startup.

### Loot & odds

#### Scavs you kill

**Check the pockets first, then the rig and backpack.** Each regular AI Scav and Scav sniper gets one roll when SPT generates their gear. By default, that's a **7% chance of a loose card**, a **3% chance of a sealed booster** and a **90% chance of neither**.

TTC looks for a free **1×1 slot** in that order. If all three are full or missing, the Scav keeps the original loot. Moving on to the next slot doesn't give the Scav another roll. Player Scavs, PMCs, bosses, guards and event roles are excluded.

| Pack | Share of Scav boosters | Chance per eligible Scav with room |
| --- | ---: | ---: |
| Field | 65% | 1.95% |
| Supply | 25% | 0.75% |
| Elite | 7% | 0.21% |
| Black Ops | 2% | 0.06% |
| Classified | 1% | 0.03% |

You can change these odds under **Raid loot → Scav loot**. Set either drop chance to zero to disable it. The five booster shares must add up to 100%. The same settings apply if you use **Progressive Bot System (APBS)**.

#### Static containers

**Check jackets, drawers, duffle bags, safes, ground caches, buried barrel caches and static Dead Scavs.** The Dead Scavs setting only affects bodies already placed on the map.

Each eligible container gets one loose TTC roll and one independent roll for each of the five packs. Every successful drop needs a free **1×1 slot**. A full container won't lose its existing loot to make room.

| What you might find | Default chance per eligible container with space |
| --- | ---: |
| A loose TTC card | 3.70% |
| At least one TTC booster | 7.58% |
| Any TTC card or booster | 11.00% |

You can find both in one container. The percentages overlap. Your other DaCard collections have a separate roll and can compete for the same free slots.

#### What can a single card roll?

| Rarity | Unrestricted TTC draw | Cards in the tier |
| --- | ---: | ---: |
| Common | 50% | 42 |
| Uncommon | 29% | 82 |
| Rare | 10% | 79 |
| Epic | 5% | 45 |
| Legendary | 3% | 30 |
| Secret | 2% | 22 |
| Prestige 3D | 1% | 300 |

Each card within a tier is equally likely. The **1%** is per unrestricted TTC draw. A specific Prestige card has a **1 in 30,000** chance. Higher-tier boosters narrow the pool.

| Bonus | Default roll |
| --- | --- |
| Alternate art, 2D only | 10% for each of two styles |
| Special finish, 2D only | 10% Spot Varnish, 6% series finish, 4% Rarity Glow |
| Sticker | 10% Archive, 6% Inspection, 4% TTC Monogram |
| 2D artwork foil | 10% Detail, 6% Outline, 4% Full Subject |
| 3D artwork foil | 10% across the full illustration |
| Lettering, topography, sticker | 10% each, rolled independently. The sticker roll requires a sticker. |

At these defaults, **33.18% of Tactical 2D** copies have the original art with no special finish, sticker or foil. The server owner can change the odds in the WebUI.

### Resale

**Sell your spare cards to Geek.** He also sells the TTC binder and, by default, Field and Supply packs. TTC cards are excluded from the flea market.

The **base value** is the starting point for the card calculation. The **offer** is what the trader pays after his buying coefficient. These examples use plain cards and the **63%** buy rate on a stock SPT 4.1.6 test server.

| Rarity | Default base value | Estimated Geek offer |
| --- | ---: | ---: |
| Common | 5,000 ₽ | 3,150 ₽ |
| Uncommon | 15,000 ₽ | 9,450 ₽ |
| Rare | 40,000 ₽ | 25,200 ₽ |
| Epic | 100,000 ₽ | 63,000 ₽ |
| Legendary | 250,000 ₽ | 157,500 ₽ |
| Secret | 500,000 ₽ | 315,000 ₽ |
| Prestige 3D | 50,000–5,000,000 ₽ | 31,500–3,150,000 ₽ |

#### Why are two different copies worth the same?

A Common with a **TTC Monogram** adds 100% to its 5,000 ₽ base. A Common with **alternate art** and an **Inspection sticker** adds 50% twice. Without foils or other bonuses, both are worth 10,000 ₽ and Geek would offer about **6,300 ₽** for either one at that rate.

DaCard adds a foil bonus based on the share of visible, eligible layers that rolled foil. A normal reflection on a vest or a weapon doesn't necessarily mean a bonus rolled. On a Prestige card, DaCard calculates the foil bonus from the shared Prestige template value. The individual card premium is separate.

Trader settings and other mods can affect the final offer. **Check Geek's trade screen** for the exact payout.

### Boosters

**Take the Supply Pack if you're filling gaps. Take the Classified Pack if you're chasing 3D.** Every pack contains only TTC cards.

![The five TTC booster packs with card counts and minimum rarities](media/TTC-Boosters.gif)

| Pack | Cards | Minimum per card | Reference value | Container chance | At least one 3D |
| --- | ---: | --- | ---: | ---: | ---: |
| Field | 3 | Common | 130,000 ₽ | 5% | 2.97% |
| Supply | 5 | Common | 205,000 ₽ | 2% | 4.90% |
| Elite | 3 | Rare | 400,000 ₽ | 0.5% | 13.62% |
| Black Ops | 3 | Epic | 720,000 ₽ | 0.167% | 24.87% |
| Classified | 3 | Legendary | 1,050,000 ₽ | 0.067% | 42.13% |

**Geek sells Field and Supply packs.** All five can turn up in raid. Loot chances are per eligible container with room for a pack. The last column gives the chance of opening at least one Prestige card **per pack** at default settings.

A **Classified Pack** guarantees three cards of Legendary rarity or better. Only Legendary, Secret and Prestige are in the pool, so each draw has a **1 in 6** chance of being 3D. That's **42.13%** for at least one Prestige in the pack.

### Art & finishes

**Every Tactical card has three illustrations.** Pull an AK-74N and you might get the original artwork, an Arsenal Blueprint or a Wartime Print. Factory Friday gets its own pair of styles, Raid Graffiti and Disposable Flash.

![The AK-74N, Factory Friday and Lightkeeper's Island Jetty, each shown in all three art styles](media/TTC-Alternate-Art.gif)

The original artwork rolls **80%** of the time. Each alternate has a **10%** chance and adds **50%** of the card's base value. Look for the style label on the illustration.

The finish rolls separately, so a blueprint can also have brushed steel or a rarity glow.

| Tactical finish | Chance | Added value |
| --- | ---: | ---: |
| Standard | 80% | — |
| Spot Varnish | 10% | +25% |
| Series finish | 6% | +50% |
| Rarity Glow | 4% | +100% |

**Rarity Glow** lights up the subject, dust and frame corners in the card's rarity color. The **series finish** changes with the theme. A rifle gets Brushed Steel, a piece of gear gets a Woven Patch, and a seasonal event gets an Event Ticket.

A Tactical card has **1,344 possible combinations** of art, finish, sticker and foil placement. Its Prestige edition has **56** before counting the 12 foil patterns.

#### All 20 series

| Cards | Series | Alternate art | Series finish |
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

### Foils

**Tilt the card and watch where the light catches.** On Knight, you might see a glint on his gear, a thin line around his silhouette, or a wash of color across the entire character.

![Knight rotating through Detail, Outline and Full Subject foils](media/TTC-Foils.gif)

A Tactical 2D illustration has a **20% chance** to roll one foil effect. The other **80%** have a plain illustration and can still roll foils on the rest of the card.

| Artwork foil | Chance per Tactical card |
| --- | ---: |
| Detail | 10% |
| Outline | 6% |
| Full Subject | 4% |

On **Prestige 3D** cards, the illustration has a **10% chance** to turn holographic across the whole image.

Both editions get **separate 10% foil rolls** for each of these areas.

- All the lettering, from the title down to the card number
- The topographic lines and extraction route together
- The sticker, if the card has one

Each successful roll picks from **12 foil patterns**. A card can have foil lettering and a plain picture, or catch the light in all four places. DaCard calculates the price bonus from the share of eligible layers that rolled foil.

### Stickers

**One in five copies gets a sticker.** The number matches the card in the collection. Killa is always 026, even if it's the first card you find.

![Numbered Archive, Inspection and TTC Monogram stickers on PACA Soft Armor, Killa and Fence](media/TTC-Stickers.gif)

| Sticker | Chance per card | Added value |
| --- | ---: | ---: |
| Archive | 10% | +25% |
| Inspection | 6% | +50% |
| TTC Monogram | 4% | +100% |

Each series has its own symbol and inspection code. Look for the crosshair on Iconic Weapons, the crowned skull on Bosses, or the briefcase on Traders & Quests. Prestige editions get silver stickers marked **3D**.

There are **1,800 sticker designs** across the collection. Each copy can carry one, and that sticker has its own chance to turn holographic.

### Prestige 3D

**Same raid, different angle.** Watch Killa and Tagilla against the Factory windows as both cards turn. On the right, the brothers shift against the background.

![Killa and Tagilla in Factory rotating side by side in Tactical 2D and Prestige 3D](media/TTC-Prestige-3D.gif)

Each of the 300 cards has a Prestige edition. DaCard uses a depth map to create parallax as you rotate it. The original artwork fills the taller window of the Horizon frame. Stickers and foils can still roll, while alternate art and special finishes stay exclusive to Tactical.

A Prestige card starts at **10 times the base value** of its Tactical counterpart. The Common AK-74N starts at 5,000 ₽ in 2D and 50,000 ₽ in 3D. A Secret jumps from 500,000 ₽ to 5,000,000 ₽ before bonuses.

### Credits & support

**Artwork and AI**

I used AI to generate the illustrations and help me write the code for the collection. I reviewed the artwork card by card, picked the styles for each series and went back for another pass whenever something looked off.

I have spent more time staring at the alignment of a suppressor than I ever expected to spend on a trading card.

**Credits**

- [Guro](https://sp-mod.com/mod/3090/dacard) for DaCard, its Dashboard and the renderer behind the previews.
- [Chazut](https://sp-mod.com/user/53567/chazut) for Tushonka Trading Cards.
- The SPT community for the stories, questionable decisions and raid traditions that filled these 20 series.

Tushonka Trading Cards is distributed under the [MIT License](https://github.com/Chazut/TushonkaTradingCards/blob/main/LICENSE).

**Found a problem?** Let me know in the Forge comments with the card number, the edition, your DaCard version and a screenshot. For installation problems, include the TTC and DaCard startup messages.

If you enjoy the collection, [you can buy me a coffee](https://ko-fi.com/chazut). I'd also love to see your rarest pull. 👀
