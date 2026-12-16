using UnityCheatTemplate.Data.Json;
using UnityCheatTemplate.Interfaces;
using UnityCheatTemplate.Utilities;

namespace UnityCheatTemplate.Data;

/// <summary>
/// Manages the loading, saving, and access to cheat configuration data and settings.
/// Implements both ILoadable and ISingleton interfaces for managed lifecycle and singleton access.
/// </summary>
internal sealed class DataManager : ILoadable, ISingleton
{
    /// <summary>
    /// Gets the current settings configuration loaded from disk.
    /// </summary>
    internal SettingsFile SettingsFile { get; private set; } = null!;

    /// <summary>
    /// Gets the root directory where this cheat's persisted data is stored,
    /// located under the game directory and named after <see cref="CheatInfo.Name"/>.
    /// </summary>
    internal static string MainDirectory => Path.Combine(Utils.GetPathToGame(), CheatInfo.Name + "Data");

    /// <summary>
    /// Gets the directory where menu skin JSON files are stored,
    /// located inside <see cref="MainDirectory"/>.
    /// </summary>
    internal static string SkinDirectory => Path.Combine(MainDirectory, "MenuSkins");

    /// <summary>
    /// Loads the cheat settings and configuration data from disk.
    /// </summary>
    public void Load()
    {
        if (!Directory.Exists(MainDirectory))
            Directory.CreateDirectory(MainDirectory);

        if (!Directory.Exists(SkinDirectory))
            Directory.CreateDirectory(SkinDirectory);

        SettingsFile = new();
        SettingsFile.Load(data =>
        {
            SettingsFile = data;
        });
    }

    /// <summary>
    /// Unloads and cleans up the cheat settings and configuration data.
    /// </summary>
    public void Unload()
    {
        SettingsFile = null!;
    }

    /// <summary>
    /// Saves the current cheat settings and configuration data to disk.
    /// </summary>
    internal void Save()
    {
        if (!Directory.Exists(MainDirectory))
            Directory.CreateDirectory(MainDirectory);

        if (!Directory.Exists(SkinDirectory))
            Directory.CreateDirectory(SkinDirectory);

        SettingsFile?.Save();
    }
}