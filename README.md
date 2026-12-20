# Tushonka Trading Cards

An SPT 4.1 server mod by Chazut. Requires [DaCard 2.1.0 by Guro](https://sp-mod.com/mod/3090/dacard) on the client and server. Targets SPT 4.1.5 or later in the 4.1 series. Server checks used SPT 4.1.6.

## Install

1. Stop SPT and install DaCard 2.1.0.
2. Extract `Tushonka-Trading-Cards.zip` beside `SPT_Runtime`. Confirm that `SPT_Runtime/user/mods/Chazut-TTC` contains `Tushonka.Server.dll`, `catalog.json` and the `cards` folder.
3. Start SPT and check the log for `[TTC] 600 editions, 5 packs`.
4. On the host, open `http://127.0.0.1:17864`. Save settings, restart SPT and reconnect the game. If the port is occupied, set the server process environment variable `TTC_PORT` to an available port from 1024 to 65535 before starting SPT.

No dashboard import or original TTC trader mod is needed. The WebUI binds to IPv4 loopback. It saves to `settings.json` beside the server DLL and keeps the previous save as `settings.json.bak`. Invalid settings files produce a warning and defaults apply for that session. No settings file ships in the release.

## How it works

The mod mounts its catalog during DaCard's startup, after schema initialization and before item registration. It copies DaCard's SQLite metadata into memory and replaces only the TTC collection in that copy. Assets are read from the TTC folder. The original DaCard files and database remain under DaCard's control. An older Dashboard import with the same collection ID can stay installed. TTC edits from the Dashboard are not merged. The WebUI controls the active catalog. Existing card, layer, pack and foil identifiers are preserved.

TTC separates its loose and booster pools from the global DaCard pool and calls DaCard's placement routine with its own rates and container selection. Other mods may still change available space. DaCard handles rendering, pack opening, the ledger and the Geek trader. The WebUI shows estimates based on Geek's server-side buying coefficient. The final in-game offer takes priority.

Regular AI Scavs and Scav snipers get a single additional roll after SPT fills their inventory. The default `scavDrops` values are 7% for a loose card and 3% for a sealed booster. The remaining 90% yields nothing. SPT tries pockets, tactical rig and backpack in order, preserving existing loot. The `scavPackMix` percentages split the booster chance among Field, Supply, Elite, Black Ops and Classified packs. Both settings are under **Raid loot → Scav loot** and work independently of container settings. Saved values take precedence. Missing settings inherit the defaults.

TTC also detects Progressive Bot System (APBS) when installed. APBS runs a separate loot generator for the roles it manages. TTC uses the same drop rules and SPT inventory checks on both paths.

The seven default container types, Scav odds, price examples and pack guarantees are listed in [the Forge page](MODPAGE.md). The Forge media are distributed separately from this source repository.

## Updates and removal

Back up profiles before removing any collection. Stop SPT before replacing the mod files. Keep `settings.json` for updates. To uninstall, move the `Chazut-TTC` folder out of `user/mods`. If you already imported the collection manually, DaCard will see that original copy again. If a copy is missing, DaCard's retired-item cleanup can affect existing cards, packs and binders at the next startup.

## Build

Use the .NET 10 SDK with a local SPT and DaCard installation. From PowerShell in this repository, run

```powershell
dotnet build TTC.Server.csproj -c Release -p:RuntimeDir="C:\Games\SPT-4.1\SPT_Runtime"
```

For a code-only rebuild, replace just `Tushonka.Server.dll` in an extracted TTC release with the file from `bin/Release/net10.0`. Artwork and DaCard are separate downloads. The source does not contain game assemblies, DaCard binaries, profiles or the multi-gigabyte illustrations.

To package a staged folder containing the release assets, DLL and Barlow font notice, run

```powershell
python tools/package.py .\stage\Chazut-TTC .\artifacts\Tushonka-Trading-Cards.zip
```

The optional authoring tool `tools/stage.py` extracts the approved legacy artwork export into the staging folder. Update the pinned catalog digest in the packaging script and the loader when issuing a new artwork release.

## Checks

Use an isolated SPT test copy with no live profiles.

- Run `tests/verify.py PATH_TO_CHAZUT_TTC PORT` with Python 3 to check the default catalog, texture routes and Prestige prices against the local test server.
- Run `node tests/ui.cjs` with Playwright available and `CHROME` pointing to Chrome. Use `--save` only in a test instance. It saves an alternate configuration for restart tests.
- A build with `-p:IsolatedProbe=true -o artifacts/probe` exercises the real DaCard roller, pack draws, container placement, Scav loot generation and full inventory handling. The probe writes `ttc-probe.txt` under the test server's working directory. Never ship this build.

## License

Tushonka Trading Cards is distributed under the [MIT License](LICENSE). Copyright (c) 2026 Chazut.

The release includes `LICENSE.txt` alongside the server DLL. The Barlow typeface retains its SIL Open Font License 1.1 in `Barlow-OFL.txt`. DaCard remains under its own license.
