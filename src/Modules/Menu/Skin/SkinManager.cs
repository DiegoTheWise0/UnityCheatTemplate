using UnityCheatTemplate.Data;
using UnityCheatTemplate.Data.Json;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Skin;

/// <summary>
/// Manages the set of available menu skins: built-in defaults, user skins loaded from disk,
/// selection, and persistence of the selected skin through <see cref="DataManager"/>.
/// </summary>
internal static class SkinManager
{
    /// <summary>
    /// Name of the skin used when no valid saved selection exists.
    /// </summary>
    private const string DefaultSkinName = "Midnight";

    /// <summary>
    /// All currently registered skins, in display order.
    /// </summary>
    private static readonly List<MenuSkin> _skins = [];

    /// <summary>
    /// Skins that were replaced or unregistered and are awaiting release on the next frame.
    /// </summary>
    private static readonly List<MenuSkin> _retired = [];

    /// <summary>
    /// Pending selection to apply on the next <see cref="BeginFrame"/> call, or <c>null</c> if none.
    /// </summary>
    private static MenuSkin? _pending;

    /// <summary>
    /// Cached array of skin names, kept in sync with <see cref="_skins"/>.
    /// </summary>
    private static string[] _names = [];

    /// <summary>
    /// Gets the currently active skin. Set during <see cref="Initialize"/> and updated in <see cref="BeginFrame"/>.
    /// </summary>
    internal static MenuSkin Current { get; private set; } = null!;

    /// <summary>
    /// Gets all registered skins in display order.
    /// </summary>
    internal static IReadOnlyList<MenuSkin> Skins => _skins;

    /// <summary>
    /// Gets the display names of all registered skins, in the same order as <see cref="Skins"/>.
    /// </summary>
    internal static string[] Names => _names;

    /// <summary>
    /// Gets the index of <see cref="Current"/> within <see cref="Skins"/>, or 0 if it is not found.
    /// </summary>
    internal static int CurrentIndex => Mathf.Max(0, _skins.IndexOf(Current));

    /// <summary>
    /// Gets a human-readable status message describing the most recent skin operation.
    /// </summary>
    internal static string Status { get; private set; } = string.Empty;

    /// <summary>
    /// Raised on the frame a new skin becomes active via <see cref="BeginFrame"/>.
    /// </summary>
    internal static event Action<MenuSkin>? SkinChanged;

    /// <summary>
    /// Initializes the manager: registers built-in skins, loads skin files from disk,
    /// and resolves the active skin from the saved selection, falling back to
    /// <see cref="DefaultSkinName"/> and then to the first registered skin.
    /// </summary>
    internal static void Initialize()
    {
        // Seed built-ins first so their order in the list is deterministic,
        // then let disk files override them by name. Missing built-in files
        // are exported during registration so users can edit them.
        RegisterBuiltIns();
        LoadFromDirectory();

        string? savedName = Singleton<DataManager>.Instance.SettingsFile?.s_SelectedSkin;
        MenuSkin? saved = !string.IsNullOrWhiteSpace(savedName)
            ? _skins.Find(s => string.Equals(s.Name, savedName, StringComparison.OrdinalIgnoreCase))
            : null;

        Current = saved
            ?? _skins.Find(s => string.Equals(s.Name, DefaultSkinName, StringComparison.OrdinalIgnoreCase))
            ?? _skins[0];

        RefreshNames();
    }

    /// <summary>
    /// Releases all skins, clears internal state, and persists settings.
    /// </summary>
    internal static void Shutdown()
    {
        foreach (MenuSkin skin in _skins) skin.Release();
        foreach (MenuSkin skin in _retired) skin.Release();

        _skins.Clear();
        _retired.Clear();
        _pending = null;
        Current = null!;
        RefreshNames();

        Singleton<DataManager>.Instance?.Save();
    }

    /// <summary>
    /// Applies any pending selection and releases retired skins. Must be called once per frame.
    /// </summary>
    internal static void BeginFrame()
    {
        if (_pending != null)
        {
            MenuSkin old = Current;
            Current = _pending;
            _pending = null;

            if (!ReferenceEquals(old, Current))
            {
                var settings = Singleton<DataManager>.Instance.SettingsFile;
                if (settings != null)
                {
                    settings.s_SelectedSkin = Current.Name;
                    Singleton<DataManager>.Instance.Save();
                }

                SkinChanged?.Invoke(Current);
            }
        }

        if (_retired.Count > 0)
        {
            foreach (MenuSkin skin in _retired)
                if (!ReferenceEquals(skin, Current)) skin.Release();
            _retired.Clear();
        }
    }

    /// <summary>
    /// Registers a skin, replacing any existing skin with the same name (case-insensitive).
    /// </summary>
    /// <param name="skin">The skin to register.</param>
    internal static void Register(MenuSkin skin)
    {
        int i = _skins.FindIndex(s => string.Equals(s.Name, skin.Name, StringComparison.OrdinalIgnoreCase));

        if (i < 0)
        {
            _skins.Add(skin);
        }
        else
        {
            MenuSkin old = _skins[i];
            _skins[i] = skin;

            if (ReferenceEquals(Current, old) || ReferenceEquals(_pending, old))
                _pending = skin;

            if (!ReferenceEquals(old, skin))
                _retired.Add(old);
        }

        RefreshNames();
    }

    /// <summary>
    /// Unregisters the skin with the given name. Fails if it is the last remaining skin.
    /// </summary>
    /// <param name="name">The name of the skin to remove.</param>
    /// <returns><c>true</c> if the skin was removed; otherwise <c>false</c>.</returns>
    internal static bool Unregister(string name)
    {
        int i = _skins.FindIndex(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
        if (i < 0 || _skins.Count <= 1) return false;

        MenuSkin skin = _skins[i];
        _skins.RemoveAt(i);
        _retired.Add(skin);

        if (ReferenceEquals(Current, skin) || ReferenceEquals(_pending, skin))
            _pending = _skins[0];

        RefreshNames();
        return true;
    }

    /// <summary>
    /// Queues the skin with the given name as the next active skin.
    /// </summary>
    /// <param name="name">The name of the skin to select.</param>
    /// <returns><c>true</c> if a matching skin was found; otherwise <c>false</c>.</returns>
    internal static bool Select(string name)
    {
        MenuSkin? skin = _skins.Find(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
        if (skin == null) return false;

        _pending = skin;
        return true;
    }

    /// <summary>
    /// Queues the skin at the given index as the next active skin.
    /// </summary>
    /// <param name="index">The index of the skin in <see cref="Skins"/>.</param>
    internal static void Select(int index)
    {
        if (index >= 0 && index < _skins.Count)
            _pending = _skins[index];
    }

    /// <summary>
    /// Queues the given skin as the next active skin, registering it first if necessary.
    /// </summary>
    /// <param name="skin">The skin to select.</param>
    internal static void Select(MenuSkin skin)
    {
        if (!_skins.Contains(skin)) Register(skin);
        _pending = skin;
    }

    /// <summary>
    /// Loads all skin JSON files from <see cref="DataManager.SkinDirectory"/> and registers them.
    /// </summary>
    /// <returns>The number of skins successfully loaded.</returns>
    internal static int LoadFromDirectory()
    {
        int count = 0;

        try
        {
            foreach (string file in Directory.GetFiles(DataManager.SkinDirectory, "*.json"))
            {
                try
                {
                    MenuSkin? skin = MenuSkin.FromJson(File.ReadAllText(file));
                    if (skin == null) continue;

                    if (string.IsNullOrWhiteSpace(skin.Name))
                        skin.Name = Path.GetFileNameWithoutExtension(file);

                    Register(skin);
                    count++;
                }
                catch (Exception ex)
                {
                    CheatLogger.Error($"Failed to load skin '{file}': {ex.Message}");
                }
            }

            Status = $"Loaded {count} skin(s) from disk";
        }
        catch (Exception ex)
        {
            Status = "Could not read skin folder";
            CheatLogger.Error($"Failed to scan skin directory: {ex.Message}");
        }

        return count;
    }

    /// <summary>
    /// Serializes the given skin to JSON and writes it to <see cref="DataManager.SkinDirectory"/>.
    /// </summary>
    /// <param name="skin">The skin to export.</param>
    /// <returns>The full path of the written file, or <c>null</c> if the export failed.</returns>
    internal static string? Export(MenuSkin skin)
    {
        try
        {
            Directory.CreateDirectory(DataManager.SkinDirectory);

            string fileName = string.Join("_", skin.Name.Split(Path.GetInvalidFileNameChars())) + ".json";
            string path = Path.Combine(DataManager.SkinDirectory, fileName);
            File.WriteAllText(path, skin.ToJson());

            Status = $"Exported to {fileName}";
            return path;
        }
        catch (Exception ex)
        {
            Status = "Export failed";
            CheatLogger.Error($"Failed to export skin '{skin.Name}': {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Opens the skin directory in the system file browser.
    /// </summary>
    internal static void OpenFolder()
    {
        try
        {
            Directory.CreateDirectory(DataManager.SkinDirectory);
            Application.OpenURL("file:///" + DataManager.SkinDirectory.Replace('\\', '/'));
        }
        catch (Exception ex)
        {
            CheatLogger.Error($"Failed to open skin folder: {ex.Message}");
        }
    }

    /// <summary>
    /// Registers the built-in skins (Midnight, Crimson, Emerald, Ocean, Daylight),
    /// exporting each to disk when no file with that name is present yet.
    /// </summary>
    private static void RegisterBuiltIns()
    {
        AddIfMissing(MenuSkin.Dark("Midnight", MenuSkin.Hex("#7c6cff")));
        AddIfMissing(MenuSkin.Dark("Crimson", MenuSkin.Hex("#e5484d")));
        AddIfMissing(MenuSkin.Dark("Emerald", MenuSkin.Hex("#30c48d")));
        AddIfMissing(MenuSkin.Dark("Ocean", MenuSkin.Hex("#3b9cff")));
        AddIfMissing(MenuSkin.Light("Daylight", MenuSkin.Hex("#5b5bf0")));
        RefreshNames();
    }

    /// <summary>
    /// Adds a built-in skin to the registry and exports it to disk if no skin
    /// with the same name is already registered.
    /// </summary>
    /// <param name="skin">The built-in skin to add.</param>
    private static void AddIfMissing(MenuSkin skin)
    {
        if (_skins.Exists(s => string.Equals(s.Name, skin.Name, StringComparison.OrdinalIgnoreCase)))
            return;

        _skins.Add(skin);
        Export(skin);
    }

    /// <summary>
    /// Rebuilds <see cref="_names"/> from the current <see cref="_skins"/> list.
    /// </summary>
    private static void RefreshNames() => _names = _skins.Select(s => s.Name).ToArray();
}