using UnityCheatTemplate.Data;
using UnityCheatTemplate.Modules.Menu.Core;
using UnityCheatTemplate.Modules.Menu.Widgets;

namespace UnityCheatTemplate.Modules.Menu.Tabs;

/// <inheritdoc />
internal sealed class SettingsTab : CheatMenuTab
{
    /// <inheritdoc />
    internal override string TabName => "Settings";

    /// <inheritdoc />
    internal override uint TabIndex => 1;

    private readonly SkinPickerWidget _skinPickerWidget = new();

    /// <inheritdoc />
    internal override void OnGUI()
    {
        UIWidgets.DrawButton("Save Settings", "Save the current settings", Singleton<DataManager>.Instance.Save);
        _skinPickerWidget.Draw();
    }
}
