using UnityCheatTemplate.Data;
using UnityCheatTemplate.Modules;
using UnityCheatTemplate.Mono;

namespace UnityCheatTemplate;

/// <summary>
/// Provides static methods for loading and unloading the entire cheat system.
/// This class serves as the primary entry point for initializing and cleaning up all cheat components.
/// </summary>
internal static class Loader
{
    /// <summary>
    /// Initializes and loads the complete cheat system with all its dependencies.
    /// This method should be called to start the cheat functionality.
    /// </summary>
    internal static void Load()
    {
        try
        {
            Singleton<DataManager>.Instance.Load();
            CheatLogger.Load();
            CheatLogger.Info($"Loading {CheatInfo.Name} v{CheatInfo.Version}");
            MonoCheat.Load();
            CheatLogger.Info($"{CheatInfo.Name} Successfully injected!");
        }
        catch (Exception ex)
        {
            if (CheatLogger.Loadded)
                CheatLogger.Error($"{CheatInfo.Name} Failed to inject: {ex}");
        }
    }

    /// <summary>
    /// Safely unloads and cleans up the entire cheat system.
    /// This method should be called to properly disable and remove all cheat functionality.
    /// </summary>
    /// <remarks>
    internal static void Unload()
    {
        CheatLogger.Info($"Unloading {CheatInfo.Name} v{CheatInfo.Version}");
        try
        {
            MonoCheat.Unload();
            Singleton<DataManager>.Instance.Unload();
            Singleton<DataManager>.Dispose();
            CheatLogger.Unload();
            CheatLogger.Info($"{CheatInfo.Name} Successfully unloaded!");
        }
        catch (Exception ex)
        {
            CheatLogger.Error($"{CheatInfo.Name} Failed to unload: {ex}");
        }
    }
}