using UnityCheatTemplate.Modules.Menu.Core;
using UnityCheatTemplate.Modules.Menu.Skin;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A skin picker widget that combines a skin dropdown with reload, export,
/// and open-folder buttons, plus a status label.
/// </summary>
/// <param name="label">The text label displayed for this widget.</param>
internal sealed class SkinPickerWidget(string label = "Skin") : MenuWidget(label, "Choose the menu skin")
{
    /// <summary>
    /// The dropdown used to select the active skin.
    /// Its <see cref="MenuWidget{T}.Changed"/> callback forwards to <see cref="SkinManager.Select"/>.
    /// </summary>
    private readonly DropdownWidget _dropdown = new(label, [], "Choose the menu skin") { Changed = SkinManager.Select };

    /// <summary>
    /// Draws the skin dropdown, the action buttons, and the status label.
    /// </summary>
    internal void Draw()
    {
        _dropdown.Options = SkinManager.Names;
        _dropdown.Value = SkinManager.CurrentIndex;
        _dropdown.Draw();

        UIWidgets.DrawBeginHorizontal();
        UIWidgets.DrawButton("Reload", "Rescan the skin folder (re-applies edited JSON files)", () => SkinManager.LoadFromDirectory(), 90);
        UIWidgets.DrawButton("Export", "Write the current skin to the skin folder as JSON", () => SkinManager.Export(SkinManager.Current), 90);
        UIWidgets.DrawButton("Open folder", "Open the skin folder", SkinManager.OpenFolder, 100);
        UIWidgets.DrawEndHorizontal();

        if (!string.IsNullOrEmpty(SkinManager.Status))
            GUILayout.Label(SkinManager.Status, St.LabelDim);
    }
}