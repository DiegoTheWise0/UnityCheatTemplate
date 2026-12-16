using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A multi-line text input widget.
/// Extends <see cref="TextFieldWidget"/> by rendering a resizable-height text area
/// instead of a single-line field.
/// </summary>
/// <param name="label">The text label displayed for this widget.</param>
/// <param name="width">The width of the input control in pixels.</param>
/// <param name="height">The height of the text area in pixels.</param>
/// <param name="tooltip">The tooltip text shown when hovering over this widget.</param>
internal sealed class TextAreaWidget(string label = "", int width = 200, int height = 100, string tooltip = "")
    : TextFieldWidget(label, width, tooltip)
{
    /// <summary>
    /// Draws the multi-line text area control.
    /// </summary>
    /// <returns>
    /// The current text value after any user edits.
    /// </returns>
    protected override string DrawInput()
        => GUILayout.TextArea(Value, St.TextArea, GUILayout.Width(Width), GUILayout.Height(height));
}