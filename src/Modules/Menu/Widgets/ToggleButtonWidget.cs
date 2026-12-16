using UnityCheatTemplate.Modules.Menu.Core;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A button that toggles a boolean value on click.
/// Renders with the accent style when active and the default button style when inactive.
/// </summary>
/// <param name="label">The text label displayed on the button.</param>
/// <param name="tooltip">The tooltip text shown when hovering over this widget.</param>
/// <param name="width">The width of the button in pixels.</param>
internal sealed class ToggleButtonWidget(string label, string tooltip = "", float width = 120) : MenuWidget<bool>(label, tooltip)
{
    /// <summary>
    /// Draws the toggle button and flips the value when clicked.
    /// </summary>
    /// <returns>
    /// The button rectangle, used as the tooltip hover area.
    /// </returns>
    protected override Rect OnDraw()
    {
        if (GUILayout.Button(Label, Value ? St.ButtonAccent : St.Button, GUILayout.Width(width)))
            Value = !Value;

        return GUILayoutUtility.GetLastRect();
    }
}