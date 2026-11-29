# Windows Build

## Build configuration

- Project: Sleeping Giant Game
- Unity Editor: 6000.3.9f1
- Platform: Windows 64-bit
- Scripting backend: Mono
- Startup scene: `Assets/Scenes/TestScene.unity`

## Build requirements

Install Unity Editor 6000.3.9f1 with **Windows Build Support (Mono)** through Unity Hub. Open this repository with that Editor version and wait for asset import and script compilation to finish.

## Create a build

The Windows player can be built from the repository root with the Unity CLI:

```sh
unity build --target StandaloneWindows64 --output "Builds/Windows/Sleeping Giant Game.exe"
```

Or, in the Unity Editor, open **File > Build Profiles**, select **Windows**, confirm `Assets/Scenes/TestScene.unity` is enabled in the scene list, and choose **Build**. Save the output to `Builds/Windows`.

The repository ignores `Builds/`, so generated players are not committed. To share a build, zip the complete output folder. Keep the executable together with its `_Data` directory and Unity runtime files.

## Play

Extract the build folder on a Windows 64-bit PC and launch `Sleeping Giant Game.exe`.

- `W`, `A`, `S`, `D`: move
- Mouse: look around
- Left mouse button: shave
- `Space`: jump
- `Left Shift`: sprint
- `C`: crouch
- `E`: sell collected hair when standing in the selling station area
- Walk into the upgrade shop area to open it. Use its buttons to purchase upgrades and press `Escape` to close it.

The game stores its save data in Unity's platform-specific `Application.persistentDataPath`.
