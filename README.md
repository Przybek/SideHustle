# Side Hustle · Pinebay 0.4

Open this project in Unity 6000.3.2f1 with Windows build support. Open `Assets/Pinebay.unity` and press Play. The scene starts with Harbor and assembles the city at runtime. See [PLAY.txt](PLAY.txt) for controls, neighborhoods, LAN setup and save migration.

## Build and package

**Side Hustle > Build Windows** runs `MakeTown.Build`. It regenerates the startup scene, configures URP and writes `../SideHustle-0.4-Windows/Side Hustle.exe`. **Side Hustle > Prepare scene** regenerates the startup scene without building the player. Keep custom world changes in the source files because these commands replace the scene.

Copy `CREDITS.txt`, `PLAY.txt`, `Lato-OFL.txt` and `Barlow-OFL.txt` into the player directory. Package the executable alongside its data, libraries and runtime folders. Exclude folders marked `DoNotShip`.

## Source guide

- `Borough.cs`, `Outskirts.cs`, `District.cs` and `Scenery.cs` generate blocks, buildings, interiors, vegetation and characters.
- `Harbor.cs` handles player input, interactions, the clock and saves. `TownState.cs`, `Shops.cs` and `LuckyGull.cs` implement the economy, inventory, construction, save upgrades and casino games.
- `Pickup.cs` handles driving, collisions and the chase camera. `Items.cs` builds gear and animates the hands.
- `Atlas.cs` renders the street map and minimap. Keep its road grid aligned with `Borough.cs` when changing the layout. `HUD.cs` handles the menus and phone.
- `Coop.cs` runs direct LAN sessions. The host applies transactions, simulates the pickup and saves the shared town.
- `Soundscape.cs` synthesizes music and effects. Generated menu, app and inventory illustrations live in `Assets/Resources`. The project includes the OFL notices for Lato and Barlow Condensed.

## Local checks

Create `../Playtest04` beside the Windows build directory. Run the player with `--playtest` for the scripted checks and screenshots in `Checks.cs`. Keep the window visible for captures. For the separate loopback check, start one copy with `--playtest --local-server` and a second with `--playtest --local-guest`. These modes use an isolated town and skip normal saves.

## 3D assets

The 42 selected models from the local Quaternius packs are listed in [CREDITS.txt](CREDITS.txt) along with the four canopy textures. The game loads the baked meshes in StreetModels.cs. Traffic.cs handles avenue traffic and host-side braking. To refresh meshes after changing the selection, run `python Tools/bake_models.py` from the project with the original packs available in the sibling folder `MODELE Z NETA`. The built player works without that folder or Python.

## 0.4 residents and deliveries

`Wardrobe.cs` generates twelve outfit styles with skinning and facial blend shapes. `Resident.cs` samples the UAL clips and blends poses on a 23-bone rig. `Residents.cs` places the six named contacts, service staff, walkers and park visitors. `NeighborJobs.cs` validates the shared route, proximity, timing and daily rewards on the host. See [JOBS.txt](JOBS.txt) for the routes. Progress is stored in the existing v3 save, so both clients should run 0.4.

The two added asset banks are part of the project. Rebuild only when changing the selections. Run `python Tools/bake_motion.py` with NumPy to extract the 18 non-root-motion clips from both Standard UAL GLBs. Run `python Tools/bake_streetlife.py` with Pillow for the 32 additional street models. Retain the source folder layout under `../MODELE Z NETA`. [LIFE-CREDITS.txt](LIFE-CREDITS.txt) and [MOTION-CREDITS.txt](MOTION-CREDITS.txt) identify the source packs and adaptations.

## Współpraca

1. Zainstaluj Unity **6000.3.2f1** (Unity Hub) z modułem Windows Build Support.
2. `git clone` repozytorium, otwórz folder w Unity Hub → *Add project from disk*. Pierwsze otwarcie odbudowuje `Library/`, więc potrwa kilka minut.
3. Pracuj na własnej gałęzi (`git switch -c nazwa-zmiany`) i wystawiaj Pull Request do `main`.
4. Scena `Pinebay.unity` jest generowana przez **Side Hustle > Prepare scene**. Zmiany świata wprowadzaj w skryptach, nie ręcznie w scenie, żeby uniknąć konfliktów.
5. Zawsze commituj pliki `.meta` razem z assetami.
