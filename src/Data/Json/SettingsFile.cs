#pragma warning disable CS0649

namespace UnityCheatTemplate.Data.Json;

/// <summary>
/// Represents the cheat settings configuration file with serializable properties.
/// Contains all user-configurable settings for the cheat application.
/// </summary>
internal sealed class SettingsFile : JsonFile<SettingsFile>
{
    /// <summary>
    /// Gets the directory path where the settings file is stored (game installation directory).
    /// </summary>
    internal override string FilePath => DataManager.MainDirectory;

    /// <summary>
    /// Gets the name of the settings JSON file.
    /// </summary>
    internal override string FileName => $"{CheatInfo.Name.ToLower().Trim()}_settings.json";

    public string s_SelectedSkin = string.Empty;
    public bool b_Esp;
    public float f_EspRange = 500f;
    public bool b_Tracer;
}