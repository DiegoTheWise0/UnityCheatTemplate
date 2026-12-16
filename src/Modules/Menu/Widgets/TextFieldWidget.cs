using UnityCheatTemplate.Modules.Menu.Core;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A single-line text input widget.
/// Subclasses can override <see cref="DrawInput"/> to customize the input control.
/// </summary>
internal class TextFieldWidget : MenuWidget<string>
{
    /// <summary>
    /// Gets the width of the input control in pixels.
    /// </summary>
    protected int Width { get; }

    /// <summary>
    /// Creates a new text field widget.
    /// </summary>
    /// <param name="label">The text label displayed for this widget.</param>
    /// <param name="width">The width of the input control in pixels.</param>
    /// <param name="tooltip">The tooltip text shown when hovering over this widget.</param>
    internal TextFieldWidget(string label = "", int width = 200, string tooltip = "") : base(label, tooltip)
    {
        Width = width;
        Value = "";
    }

    /// <summary>
    /// Ensures the value is never <c>null</c>, defaulting to an empty string.
    /// </summary>
    protected override void Validate() => Value ??= "";

    /// <summary>
    /// Draws the optional label above the input control.
    /// </summary>
    /// <returns>
    /// The widget rectangle, used as the tooltip hover area.
    /// </returns>
    protected override Rect OnDraw()
    {
        GUILayout.BeginVertical(St.Control);

        if (!string.IsNullOrEmpty(Label))
            GUILayout.Label(Label, St.LabelDim);

        Value = DrawInput();
        GUILayout.EndVertical();

        return GUILayoutUtility.GetLastRect();
    }

    /// <summary>
    /// Draws the input control and returns the resulting text.
    /// Subclasses can override this to render a different kind of input.
    /// </summary>
    /// <returns>
    /// The current text value after any user edits.
    /// </returns>
    protected virtual string DrawInput()
        => GUILayout.TextField(Value, St.TextField, GUILayout.Width(Width), GUILayout.Height(Skin.ControlHeight));
}