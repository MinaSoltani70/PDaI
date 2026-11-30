# Sleeping Giant — Incremental Shaving Game

*A Unity game prototype developed for the Product Design and Implementation (PDaI) course at Oulu University of Applied Sciences (Oamk).*

## About the game

**Sleeping Giant** is a single-player incremental game in which the player collects hair from a giant, sells it for coins, and buys upgrades that make collecting hair more efficient. The current project focuses on demonstrating the complete core gameplay loop rather than final artwork or a finished commercial game.

**Core loop:** Shave hair → collect hair → sell hair → earn coins → buy upgrades → repeat.

> **Development status:** Playable MVP prototype. The main development scene is `Assets/Scenes/TestScene.unity`. Features and branches that have not yet been merged into `main` are listed under [Work in progress](#work-in-progress).

## Current features

- **First-person movement** using a character controller and mouse look.
- **Shaving interaction** with a centered crosshair, a circular cutting-area indicator, and hair harvesting.
- **Mesh-based hair rendering**, including adjustable density and hair regrowth.
- **Limited hair inventory**: shaving/harvesting stops when the inventory is full.
- **Selling station**: exchange collected hair for coins.
- **Upgrade shop**: purchase upgrades with coins, including shaving-speed and backpack-capacity upgrades.
- **Gameplay HUD** showing hair inventory and coin balance.
- **Persistent save data** for coin balance, hair inventory, and purchased upgrade levels.

## Requirements and technology

| Component | Verified version or implementation |
| --- | --- |
| Unity Editor | **Unity 6.3 LTS — `6000.3.9f1`** |
| Target platform | **Windows, 64-bit** |
| Language | **C#** |
| Rendering pipeline | **High Definition Render Pipeline (HDRP)** |
| HDRP package | `com.unity.render-pipelines.high-definition` **17.3.0** |
| Input System package | `com.unity.inputsystem` **1.18.0** |
| Cinemachine package | `com.unity.cinemachine` **3.1.7** |
| UI | Unity UI and TextMesh Pro |
| Player controller | Unity Starter Assets first-person controller (included in `Assets/`) |
| Save format | JSON via Unity `JsonUtility` |

The project's `Packages/manifest.json` also includes **Universal Render Pipeline 17.3.0** and **Multiplayer Center 1.0.1**. These packages being installed does **not** mean that the game uses URP for rendering or implements multiplayer. The project is currently configured around HDRP and single-player gameplay.

The manifest is the source of truth for the complete package and built-in Unity module list. Unity will resolve the declared dependencies when the project is opened.

**Development tools:** Unity Hub and a C# editor such as Visual Studio Code are useful. A separately installed .NET SDK or a coding-assistant extension is **not** required simply to open and play the Unity project.

## Getting started

1. Install **Unity Hub** and Unity Editor **`6000.3.9f1`**. For a Windows build, ensure the appropriate Windows Build Support module is installed if Unity Hub requires it.
2. Clone the repository:

   ```bash
   git clone https://github.com/MinaSoltani70/PDaI.git
   ```

3. In Unity Hub, choose **Add project from disk** and select the cloned repository's Unity project folder (the folder containing `Assets`, `Packages`, and `ProjectSettings`).
4. Open it with **Unity `6000.3.9f1`** and allow Unity to import assets and compile scripts.
5. In the Project window, open **`Assets/Scenes/TestScene.unity`**.
6. Check the Console for compilation errors, then press **Play**.

The game uses HDRP, so rendering performance and appearance depend on the machine's graphics capabilities and drivers.

## Controls

| Action | Input |
| --- | --- |
| Move | `W`, `A`, `S`, `D` |
| Look around | Mouse |
| Jump | `Space` |
| Sprint | `Left Shift` |
| Shave hair | Hold left mouse button while aiming at hair |
| Sell hair | `E` while in the selling station area |
| Open upgrade shop | Walk into the upgrade shop area (current `TestScene` configuration) |
| Buy an upgrade | Use the shop UI buttons |
| Close upgrade shop | `Esc` |

The on-screen **H-key help panel** is implemented in [PR #45](https://github.com/MinaSoltani70/PDaI/pull/45) but is not part of `main` until that PR is merged.

## Gameplay systems

### Shaving and hair

`BasicShavingTool` detects the target with a sphere cast (falling back to a raycast) and calls the `IShaveable` interface. Hair harvesting is capped by the remaining inventory capacity. `HairSpawner` handles mesh-based hair blades, batching, and configurable regrowth; the cutting ring provides visual feedback around the targeted surface.

### Inventory, economy, and upgrades

- `HairInventoryManager` tracks hair units, capacity, and available space. The base capacity configured in `TestScene` is **100 hair units**, before upgrades.
- `HairSellingStation` exchanges carried hair for coins when the player presses `E` in its interaction zone.
- `EconomyManager` handles adding and spending coins.
- `UpgradeManager` manages upgrade levels, prices, prerequisites, and purchases. Upgrade definitions are **ScriptableObject assets** under `Assets/Scripts/Upgrades/Data/`.
- `ShavingToolUpgrades` applies purchased changes to the shaving tool; other listeners apply their respective upgrades.

For example, the configured **Speed** upgrade has three purchasable levels, with multipliers **1.2×**, **1.5×**, and **2×** relative to the base shaving speed. Upgrade availability may depend on prerequisites, so players must unlock the relevant items in the shop.

### Save system

`SaveManager` stores the coin balance, current hair inventory, and purchased upgrade levels in:

```text
Application.persistentDataPath/game_save.json
```

This path resolves to an operating-system-specific folder outside the Git repository. The project uses Unity's built-in JSON serialization; there is no separate database requirement for the MVP.

## Project structure

```text
Assets/
├── Scenes/
│   └── TestScene.unity           # Main gameplay prototype
├── Scripts/
│   ├── FPC/                     # Starter Assets first-person controller
│   ├── HairShaving/             # Hair rendering, shaving, regrowth, HUD
│   ├── Shop/                    # Inventory, selling, economy
│   ├── Upgrades/
│   │   └── Data/                # Upgrade definitions (ScriptableObjects)
│   └── SaveSystem/              # JSON save/load
Packages/
│   └── manifest.json            # Unity package dependencies
ProjectSettings/
│   └── ProjectVersion.txt       # Required Unity Editor version
README.md
```

Other assets, settings, and example scenes are also present. The tree above highlights the principal files and folders involved in the gameplay loop rather than listing every asset.

## Creating a Windows build

The repository is a **Unity project**, not a precompiled `.exe`. To create a Windows player:

1. Open the project in Unity `6000.3.9f1`.
2. Open **File → Build Profiles** and select/create the **Windows** profile.
3. Set the target to **Windows 64-bit**.
4. **Ensure `Assets/Scenes/TestScene.unity` is enabled in the build's scene list.** The current `main` branch's global `EditorBuildSettings.asset` still references an older, disabled scene, so this step is necessary when using those global settings.
5. Choose **Build** and select an output directory such as `Builds/Windows/`.
6. Keep the executable, its associated `_Data` folder, and the Unity runtime files together when sharing a build.

Generated builds under `Builds/` are excluded by `.gitignore` and should not be committed.

A more detailed Windows build guide is being reviewed in [PR #47](https://github.com/MinaSoltani70/PDaI/pull/47). This README does not claim that a release-ready Windows executable has already been published.

## Testing and verification

The team performs manual testing in Unity to verify gameplay behavior and integration. Tested scenarios include shaving and collecting hair, reaching the inventory limit, purchasing a shaving-speed upgrade, and restoring a purchased upgrade after restarting Play mode.

A separate experiment evaluates hair-rendering feasibility at several densities; the experiment scene, Windows development build profile, and measurements are proposed in [PR #48](https://github.com/MinaSoltani70/PDaI/pull/48). Those experimental assets should not be treated as part of `main` until merged. The results are preliminary and hardware-dependent.

Editor-only test shortcuts in `GameplayHUD` (when the Unity Input System is enabled) include **F1** to add 10 hair and **F2** to add 100 coins. These are development aids, not normal player controls.

## Work in progress

As of **30 November 2026**, these contributions have open pull requests:

- [PR #45 — Player instructions UI and H-key toggle](https://github.com/MinaSoltani70/PDaI/pull/45)
- [PR #47 — Windows build workflow documentation](https://github.com/MinaSoltani70/PDaI/pull/47)
- [PR #48 — Hair rendering feasibility experiment](https://github.com/MinaSoltani70/PDaI/pull/48)

Further hair-density optimization, advanced progression, and additional polish can be addressed after the MVP. Check the [Issues](https://github.com/MinaSoltani70/PDaI/issues) and [Pull Requests](https://github.com/MinaSoltani70/PDaI/pulls) pages for the current status.

## Team and contributions

Contributors (alphabetical by first name):

- **Andrei Bobrenko**
- **Mina Soltani**
- **Rahima Latif**
- **Tim D'Amato**

This project is developed by a team of Bachelor's degree students in Information Technology at Oulu University of Applied Sciences (Oamk) as part of the **Product Design and Implementation** course (15 ECTS credits). The team coordinates work through GitHub issues, branches, pull requests, and code reviews.

To contribute, create an issue or choose an assigned task, work on a dedicated branch, verify your changes in Unity, and submit a pull request against `main` for review. Avoid committing Unity-generated `Library/`, `Temp/`, `Logs/`, or build output directories.

---

**Repository:** [MinaSoltani70/PDaI](https://github.com/MinaSoltani70/PDaI)  
**Project stage:** Playable educational MVP prototype

**Note:** This README reflects the current development stage of the project and may be updated as new features are implemented, technical changes are introduced, and the project progresses toward its final release.