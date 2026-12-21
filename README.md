# Side Hustle · Pinebay 0.7.2

**[Roadmap · 100 zadań](QUALITY_ROADMAP.md)** · [Co dalej](NEXT_SESSION.md) · [Testy](QA_REPORT.md) · [Edycja mapy w 2D](EDITOR_2D.md)

Open this project in Unity 6000.3.2f1 with Windows build support. Open `Assets/Pinebay.unity` and press Play. The scene starts with Harbor and assembles the city at runtime. See [PLAY.txt](PLAY.txt) for controls, neighborhoods, LAN setup and save migration.

## Region and relief

[Open the street and contour plan](Pinebay-Plan.png). The 1,600 × 1,280 m rectangle includes the harbour and river. North is +Z. One Unity unit represents one metre. The original city occupies the western bank. Four bridges connect it to Glass Yard and the roads up Crown Hill.

`Tools/PlanPinebay.py` generates `Assets/Resources/PinebayRegion.json`, `PinebaySurface.bytes`, `PinebayHeights.bytes` and the plan. Run `python Tools/PlanPinebay.py` from the project root on Windows with Pillow, NumPy and Segoe UI. These files are checked in, so playing or building from Unity needs no Python installation. The surface PNG stores pavement, road stripe and driveway masks. The 401 × 321 little-endian float grid is sampled at 4 m intervals. The player, wheels and thrown goods use the same terrain triangles.

The original 2D layout retains 2,262 entries. Runtime filters hide retired generated suburb props and adapt forest heights. Edit new streets, home sites and relief in the generator. The printed roofs inside the old centre are schematic. Changing the seed would move sites and requires new access, clearance and save tests.

## Pinebay 2D

Open **Side Hustle > Pinebay > Open 2D editor** in Edit Mode. Drag a prefab onto the plan and press **Save**. **Exit 2D** restores the workspace. The authored layer is stored in `Assets/Resources/PinebayLayout.asset`. The project includes the layout, real Unity prefab assets and the preview atlas. The initial capture only runs on explicit request when no layout exists. Read [the editor guide](EDITOR_2D.md) and [the roadmap](QUALITY_ROADMAP.md).

## Build and package

**Side Hustle > Build Windows** runs `MakeTown.Build`. It keeps the saved startup scene, configures URP and writes `../SideHustle-0.7.2-Windows/Side Hustle.exe`. **Side Hustle > Prepare scene** creates the startup scene only if missing. Save changes to the layout and the scene before building.

The build copies `PLAY.txt`, `JOBS.txt` and the `Licenses` folder (CC0 credits, third-party notices and the Lato, Barlow and Rubik licenses). Include these with the executable, data, libraries and runtime folders. Exclude folders marked `DoNotShip`.

## Source guide

- `Borough.cs`, `Outskirts.cs`, `District.cs` and `Scenery.cs` generate blocks, buildings, interiors, vegetation and characters.
- `Harbor.cs` handles player input, interactions, the clock and saves. `TownState.cs`, `Shops.cs` and `LuckyGull.cs` implement the economy, inventory, construction, save upgrades and casino games.
- `Pickup.cs` handles driving, collisions and the chase camera. `Recovery.cs` handles towing. `Items.cs` builds gear and animates the hands. `Handling.cs` manages placement and flight and `Cargo.cs` manages straps, motion and spills.
- `Atlas.cs` renders the street map and minimap. Keep its road grid aligned with `Borough.cs` when changing the layout. `Toon.cs`, `HUD.cs`, `StreetUI.cs`, `Counter.cs` and `PhoneUI.cs` cover the interface.
- `Coop.cs` runs direct LAN sessions. The host applies transactions, simulates the pickup and saves the shared town.
- `Soundscape.cs` synthesizes music and effects. Generated menu, app and inventory illustrations live in `Assets/Resources`. The project includes the OFL notices for Lato, Barlow Condensed and Rubik.

## Local checks

Create `../Playtest072` beside the Windows build directory. Run the player with `--playtest` for the scripted checks and screenshots in `Checks.cs`. Keep the window visible for captures. For the separate loopback check, start one copy with `--playtest --local-server` and a second with `--playtest --local-guest`. These modes use an isolated town and skip normal saves.

## 3D assets

The 42 selected models from the local Quaternius packs are listed in [CREDITS.txt](CREDITS.txt) along with the four canopy textures. The game loads the baked meshes in StreetModels.cs. Traffic.cs handles avenue traffic and host-side braking. To refresh meshes after changing the selection, run `python Tools/bake_models.py` from the project with the original packs available in the sibling folder `MODELE Z NETA`. The built player works without that folder or Python.

## 0.4 residents and deliveries

`Wardrobe.cs` generates twelve outfit styles with skinning and facial blend shapes. `Resident.cs` samples the UAL clips and blends poses on a 23-bone rig. `Residents.cs` places the six named contacts, service staff, walkers and park visitors. `NeighborJobs.cs` validates the shared route, proximity, timing and daily rewards on the host. See [JOBS.txt](JOBS.txt) for the routes. Progress is stored in the existing v3 save, so both clients should run 0.4.

The two added asset banks are part of the project. Rebuild only when changing the selections. Run `python Tools/bake_motion.py` with NumPy to extract the 18 non-root-motion clips from both Standard UAL GLBs. Run `python Tools/bake_streetlife.py` with Pillow for the 32 additional street models. Retain the source folder layout under `../MODELE Z NETA`. [LIFE-CREDITS.txt](LIFE-CREDITS.txt) and [MOTION-CREDITS.txt](MOTION-CREDITS.txt) identify the source packs and adaptations.

## Współpraca

1. Zainstaluj Unity **6000.3.2f1** (Unity Hub) z modułem Windows Build Support.
2. `git clone` repozytorium, otwórz folder w Unity Hub → *Add project from disk*. Pierwsze otwarcie odbudowuje `Library/`, więc potrwa kilka minut.
3. Pracuj na własnej gałęzi (`git switch -c nazwa-zmiany`) i wystawiaj Pull Request do `main`.
4. Otwórz `Assets/Pinebay.unity`. Edytuj mapę przez **Side Hustle → Pinebay → Open 2D editor**. Zapisuj `PinebayLayout.asset` razem z nowymi prefabami. Build zachowuje istniejącą scenę.
5. Zawsze commituj pliki `.meta` razem z assetami.
