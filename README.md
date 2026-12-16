# UnityCheatTemplate

A starting point for building in-game mods and cheat menus for Unity games that run on Mono. It gives you a skinnable IMGUI menu, JSON settings, hotkeys, an ESP helper and a one-command build-and-inject script, so you can get to writing the actual features.

![Unity Mono](https://img.shields.io/badge/Unity-Mono-black?logo=unity)
![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework-4.8-512bd4?logo=dotnet)
![Windows](https://img.shields.io/badge/platform-Windows-0078d4)

> [!NOTE]
> This only works on **Mono** builds. If the game folder contains `GameAssembly.dll`, it's IL2CPP and this template won't load. Look for `Managed/Assembly-CSharp.dll` instead.

## What's included

- Resizable, draggable menu window (toggle with `Insert`) with tabs, tooltips and a handful of ready-made widgets
- Menu skins stored as JSON, swappable at runtime from the Settings tab
- Settings saved to JSON next to the game
- Global hotkeys through `CustomInput`, polled with `GetAsyncKeyState`
- ESP base class that draws boxes, labels and tracers
- `CatchMono<T>` for keeping track of live `MonoBehaviour` instances
- Harmony wired up and applied on load, with `0Harmony` embedded into your DLL by Costura
- In-menu log console plus a log file
- `injector.bat`, which builds the project and injects it with SharpMonoInjector

## Requirements

- Windows
- [.NET SDK](https://dotnet.microsoft.com/download) (the `dotnet` command has to be on your PATH)
- A Unity game on Mono, with the game open when you inject

## Getting started

**1. Match the target framework.** Open the game's `Assembly-CSharp.dll` in dnSpy or ILSpy and check what it targets. Then set the same thing in `src/UnityCheatTemplate.csproj`:

```xml
<TargetFramework>net48</TargetFramework>
```

Most games use `net48` (Unity's ".NET Framework" profile) or `netstandard2.1`.

**2. Add the game's DLLs.** Copy them from the game's `<GameName>_Data/Managed` folder:

```
src/References/
├── Game/    Assembly-CSharp.dll and any other game assemblies
└── Unity/   UnityEngine.dll, UnityEngine.CoreModule.dll, UnityEngine.IMGUIModule.dll, ...
```

Everything under `References/` is picked up automatically and publicized, so you can use the game's `internal` and `private` members directly. These folders are gitignored, so nothing from the game ends up in your repo.

**3. Name your cheat.** Edit `src/CheatInfo.cs`:

```csharp
internal const string Name = "MyCheat";
internal static Version Version = new(1, 0, 0);
internal const string GUID = "com.yourname.mycheat";
```

`Name` is also used for the data folder, settings file and log file names, and the menu title.

**4. Point the injector at your game.** Run `injector.bat` and pick `[4] Settings`, or just run the script and answer the prompts. You'll need the **project name** and the game's **process name** (the `.exe` name without the extension).

> [!IMPORTANT]
> The injector looks for `src/bin/<ProjectName>.dll` and calls `<ProjectName>.Loader.Load`. If you rename the project, rename the `.csproj` and the root namespace to match, or the injection will fail.

**5. Build and inject.** Start the game, run `injector.bat`, choose `[1] Inject DLL into process`. Press `Insert` in game to open the menu.

## injector.bat

A batch file wrapping a PowerShell script. It downloads and builds [SharpMonoInjector](https://github.com/warbler/SharpMonoInjector) into `submodules/` on first use.

```
[1] Inject DLL into process
[2] Build project only
[3] Rebuild injector
[4] Settings
[X] Exit
```

You can also skip the menu:

```bat
injector.bat -Action Inject
injector.bat -Action Build
```

Your choices are saved to `injector.settings.json`, which is gitignored. With auto-build on (the default), injecting also builds in Release first. The script checks that the game is running before it builds, so you don't wait on a build just to find that out.

## Building your cheat

### Settings

Add public fields to `src/Data/Json/SettingsFile.cs`. They're serialized with Unity's `JsonUtility`, so stick to public fields and types it supports (no dictionaries).

```csharp
public bool b_Godmode;
public float f_Speed = 5f;
```

The `b_` / `f_` / `s_` prefixes are just the convention used here. Read them anywhere with:

```csharp
var settings = Singleton<DataManager>.Instance.SettingsFile;
```

The Settings tab has a Save button, and `Singleton<DataManager>.Instance.Save()` does the same from code.

### Menu tabs

Subclass `CheatMenuTab` and you're done. Tabs are found by reflection at load time, so there's nothing to register. `TabIndex` sets the order (0 is About, 1 is Settings, 2 is Debug).

```csharp
internal sealed class PlayerTab : CheatMenuTab
{
    internal override string TabName => "Player";
    internal override uint TabIndex => 3;

    private readonly CheckboxWidget _god = new("Godmode", "Take no damage");
    private readonly FloatSliderWidget _speed = new("Speed", 1f, 20f);

    internal override void OnGUI()
    {
        var s = Singleton<DataManager>.Instance.SettingsFile;

        _god.Value = s.b_Godmode;
        if (_god.Draw()) s.b_Godmode = _god.Value;

        _speed.Value = s.f_Speed;
        if (_speed.Draw()) s.f_Speed = _speed.Value;
    }
}
```

Widgets keep their own `Value`, and `Draw()` returns `true` on the frame it changed (there's also a `Changed` callback). Available: `CheckboxWidget`, `ToggleButtonWidget`, `FloatSliderWidget`, `IntSliderWidget`, `DropdownWidget`, `ListBoxWidget`, `TextFieldWidget`, `TextAreaWidget`, `ColorPickerWidget`, `TabBarWidget`, `SkinPickerWidget`.

`UIWidgets` has the layout helpers: `DrawBeginSection` / `DrawEndSection` (cards), `DrawHeader`, `DrawSubheader`, `DrawButton`, `DrawDivider`, `DrawSpacer`.

Override `CanDraw()` if a tab should only show under certain conditions.

### Cheat logic

Put features in `Modules/Cheats/` as an `ISingleton`, then call them from `MonoCheat`:

```csharp
internal sealed class GodmodeCheat : ISingleton
{
    internal void Update() { /* runs every frame */ }
}
```

```csharp
// Mono/MonoCheat.cs
internal void Update()
{
    Singleton<GodmodeCheat>.Instance.Update();
    ...
}
```

Also add `Singleton<GodmodeCheat>.Dispose();` to `MonoCheat.Unload()` so it's cleaned up on unload, the same way `TriggerCheat` is.

`TriggerCheat` is included as a working example of aim-assist style logic. It's a stub: `GetMonoBehaviours()` returns an empty array until you fill it in, and the trigger is held on the middle mouse button.

### Hotkeys

```csharp
var key = new CustomInput(VKey.F5);
key.KeyDown += () => { /* pressed */ };
key.KeyHold += () => { /* held past HoldThreshold, default 0.5s */ };
key.KeyUp   += () => { /* released */ };

key.Dispose(); // when you're done with it
```

Polling happens in `MonoCheat.Update()` and only while the game window is focused. `VKey` is the Win32 virtual-key enum, mouse buttons included.

### Tracking game objects

`CatchMono<T>` is a registry of live instances. Use a Harmony patch or your own component to feed it:

```csharp
CatchMono<PlayerController>.Register(player);    // e.g. in a patch on Awake
CatchMono<PlayerController>.Unregister(player);  // and on OnDestroy

foreach (var p in CatchMono<PlayerController>.AllMonos) { ... }
```

### ESP

Subclass `EspComponent<T>` and implement `RenderEsp`. `GenericEspComponent` is a working example that reads its toggles from the settings file.

```csharp
internal sealed class PlayerEsp : EspComponent<PlayerController>
{
    internal override void RenderEsp(PlayerController p)
    {
        RenderEspElement(p.transform.position, new(1f, 2f), p.name, Color.red, 300f, tracer: true);
    }
}
```

Nothing attaches ESP components for you. Add one to each target yourself, for example while iterating a `CatchMono<T>` list:

```csharp
PlayerEsp.AddComponent(player);
```

Lower-level drawing (`DrawBox`, `DrawLine`, `DrawCircle`, `DrawLabel`, `DrawBounds`, ...) lives in `Render`.

### Skins

Skins are JSON files in `<game>/<CheatName>Data/MenuSkins/`. Colors are hex strings (`"#7c6cff"`), and each file also sets corner radius, border width, font size, control height and title bar height. The Settings tab can switch skins, export the current one and open the folder. Copy an exported file, edit it and reload to make your own.

### Dependencies

`0Harmony` is merged into your DLL by [Costura.Fody](https://github.com/Fody/Costura). To embed another library, add it under `References/` (or as a NuGet package) and list it in `src/FodyWeavers.xml`:

```xml
<IncludeAssemblies>
    0Harmony
    YourLibrary
</IncludeAssemblies>
```

Files in `src/Resources/` are embedded into the DLL as resources.

## Where things end up

Everything the cheat writes goes in `<game folder>/<CheatName>Data/`:

| Path | What |
| --- | --- |
| `<name>_settings.json` | Saved settings |
| `<name>.log` | Log file, cleared on each load |
| `MenuSkins/` | Skin JSON files |

## Project layout

```
.
├── injector.bat
└── src/
    ├── CheatInfo.cs            Name, version, GUID
    ├── Loader.cs               Entry point the injector calls (Load / Unload)
    ├── Data/                   DataManager and JSON settings and skins
    ├── Enums/                  VKey
    ├── Interfaces/             ISingleton, ILoadable
    ├── Mono/                   MonoCheat, EspComponent, SubComponent
    ├── Modules/
    │   ├── Cheats/             Your features (TriggerCheat, Esp/)
    │   ├── Menu/
    │   │   ├── Core/           Menu window, tab base class, tooltips
    │   │   ├── Tabs/           About, Settings, Debug
    │   │   ├── Widgets/        Checkbox, sliders, dropdown, ...
    │   │   └── Skin/           Skin manager and styles
    │   ├── CatchMono.cs
    │   ├── CheatLogger.cs
    │   ├── CustomInput.cs
    │   ├── Render.cs
    │   └── Singleton.cs
    ├── References/             Put game and Unity DLLs here
    ├── Resources/              Embedded resources
    └── Utilities/
```

## How it loads

1. The injector calls `Loader.Load()` inside the game process.
2. Settings and skins load from disk and the logger starts.
3. `MonoCheat` is created as a `DontDestroyOnLoad` object, Harmony runs `PatchAll()` for everything in your assembly, and the menu comes up.
4. Each frame `MonoCheat` polls input, runs your cheats' `Update()` and draws the menu in `OnGUI()`.

`Loader.Unload()` reverses all of it, so you can rebuild and re-inject without restarting the game as long as your own code cleans up after itself.

## Troubleshooting

**Injection fails or nothing happens.** Check that the game process name matches exactly, that the game is Mono and not IL2CPP, and that your target framework matches the game's. The Debug tab and the `.log` file show anything that threw during load.

**Build errors about missing `UnityEngine` types.** A Unity module DLL is missing from `References/Unity`. IMGUI needs `UnityEngine.IMGUIModule.dll`, and you'll usually want `UnityEngine.CoreModule.dll` and `UnityEngine.InputLegacyModule.dll` too.

**Menu doesn't open.** It's bound to `Insert` and the game window has to be focused. Change the key in `CheatMenuUI.Load()`.

## Disclaimer

Made for learning, modding and single-player or private games. Don't use it in online games with anti-cheat, where it can get you banned. You're responsible for what you do with it.