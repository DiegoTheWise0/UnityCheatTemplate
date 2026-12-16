using UnityCheatTemplate.Modules.Menu.Core;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A color picker widget that displays a hex value, a color swatch,
/// and R/G/B sliders for editing the color.
/// </summary>
internal sealed class ColorPickerWidget : MenuWidget<Color>
{
    /// <summary>
    /// Creates a new color picker widget initialized to white.
    /// </summary>
    /// <param name="label">The text label displayed for this widget.</param>
    /// <param name="tooltip">The tooltip text shown when hovering over this widget.</param>
    internal ColorPickerWidget(string label, string tooltip = "") : base(label, tooltip) => Value = Color.white;

    /// <summary>
    /// Draws the color picker card, including the hex readout, swatch, and RGB sliders.
    /// </summary>
    /// <returns>
    /// The card rectangle, used as the tooltip hover area.
    /// </returns>
    protected override Rect OnDraw()
    {
        Color color = Value;

        GUILayout.BeginVertical(St.Card);

        GUILayout.BeginHorizontal();
        GUILayout.Label(Label, St.Label);
        GUILayout.FlexibleSpace();
        GUILayout.Label($"#{ColorUtility.ToHtmlStringRGB(color)}", St.Value, GUILayout.Width(70));

        Rect swatch = GUILayoutUtility.GetRect(36f, 18f, GUILayout.Width(36f), GUILayout.Height(18f));
        if (Event.current.type == EventType.Repaint)
        {
            Color previous = GUI.color;
            GUI.color = Skin.PanelBorder;
            GUI.DrawTexture(swatch, Texture2D.whiteTexture);
            GUI.color = new Color(color.r, color.g, color.b, 1f);
            GUI.DrawTexture(new Rect(swatch.x + 1f, swatch.y + 1f, swatch.width - 2f, swatch.height - 2f), Texture2D.whiteTexture);
            GUI.color = previous;
        }
        GUILayout.EndHorizontal();

        color.r = Channel("R", color.r, Color.red);
        color.g = Channel("G", color.g, Color.green);
        color.b = Channel("B", color.b, Color.blue);

        GUILayout.EndVertical();

        Value = color;
        return GUILayoutUtility.GetLastRect();
    }

    /// <summary>
    /// Draws a single color channel row with a label, slider, and 0-255 numeric readout.
    /// </summary>
    /// <param name="label">The channel label (e.g. "R", "G", "B").</param>
    /// <param name="value">The current channel value in the 0-1 range.</param>
    /// <param name="fill">The color used to fill the slider bar.</param>
    /// <returns>
    /// The updated channel value after user interaction.
    /// </returns>
    private static float Channel(string label, float value, Color fill)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(label, St.LabelDim, GUILayout.Width(18));
        float result = SliderBar(value, 0f, 1f, fill);
        GUILayout.Label(Mathf.RoundToInt(result * 255f).ToString(), St.Value, GUILayout.Width(32));
        GUILayout.EndHorizontal();
        return result;
    }
}