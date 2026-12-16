using UnityCheatTemplate.Modules.Menu.Core;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A slider widget for editing a floating-point value within a defined range.
/// Displays the label and current value above a draggable bar.
/// </summary>
/// <param name="label">The text label displayed for this widget.</param>
/// <param name="min">The minimum allowed value.</param>
/// <param name="max">The maximum allowed value.</param>
/// <param name="tooltip">The tooltip text shown when hovering over this widget.</param>
internal sealed class FloatSliderWidget(string label, float min, float max, string tooltip = "") : MenuWidget<float>(label, tooltip)
{
    /// <summary>
    /// Clamps the current value into the configured min/max range.
    /// </summary>
    protected override void Validate() => Value = Mathf.Clamp(Value, min, max);

    /// <summary>
    /// Draws the slider header and draggable bar.
    /// </summary>
    /// <returns>
    /// The widget rectangle, used as the tooltip hover area.
    /// </returns>
    protected override Rect OnDraw()
    {
        GUILayout.BeginVertical(St.Control);
        ValueHeader(Value.ToString("F2"));
        Value = SliderBar(Value, min, max);
        GUILayout.EndVertical();

        return GUILayoutUtility.GetLastRect();
    }
}