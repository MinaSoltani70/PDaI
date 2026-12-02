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

In the Unity Editor, open **File > Build Profiles**, select **Windows**, confirm `Assets/Scenes/TestScene.unity` is enabled in the scene list, and choose **Build**. Set the architecture to Intel 64-bit, disable Development Build and Autoconnect Profiler, and save the output to `Builds/Windows`.

Confirm that the scripting backend is set to Mono under **Edit > Project Settings > Player > Other Settings > Configuration**.

Alternatively, the Windows player can be built from the repository root using the Unity Editor command-line interface in PowerShell:

```powershell
$unity = "C:\Program Files\Unity\Hub\Editor\6000.3.9f1\Editor\Unity.exe"
$project = (Get-Location).Path

New-Item -ItemType Directory -Force -Path "$project\Builds\Windows" | Out-Null

& $unity -batchmode -quit -projectPath "$project" -buildTarget win64 -buildWindows64Player "$project\Builds\Windows\Sleeping Giant Game.exe" -logFile "$project\Builds\Windows\Build.log"
```

Adjust the Unity installation path if necessary.

The Editor build method has been successfully tested. The command-line build could not be verified due to a Unity licensing error (missing `com.unity.editor.headless` entitlement, exit code 198). Use the Editor method if this error occurs.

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
- `H`: toggle player instructions

The game stores its save data in Unity's platform-specific `Application.persistentDataPath`.