using UnityCheatTemplate.Modules.Menu.Core;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A toggle widget that switches a boolean value on click.
/// Draws a label on the left and an animated pill-shaped switch on the right.
/// </summary>
/// <param name="label">The text label displayed for this widget.</param>
/// <param name="tooltip">The tooltip text shown when hovering over this widget.</param>
/// <param name="boldLabel">When true, renders the label using the bold style.</param>
internal sealed class CheckboxWidget(string label, string tooltip = "", bool boldLabel = false) : MenuWidget<bool>(label, tooltip)
{
    /// <summary>
    /// Width in pixels of the toggle track.
    /// </summary>
    private const float TrackW = 34f;

    /// <summary>
    /// Height in pixels of the toggle track.
    /// </summary>
    private const float TrackH = 18f;

    /// <summary>
    /// Current animation progress (0 = off, 1 = on), or <c>null</c> before the first repaint.
    /// </summary>
    private float? _anim;

    /// <summary>
    /// Draws the checkbox row and handles click input.
    /// </summary>
    /// <returns>
    /// The row rectangle, used as the tooltip hover area.
    /// </returns>
    protected override Rect OnDraw()
    {
        Rect row = GUILayoutUtility.GetRect(0f, Skin.ControlHeight, GUILayout.ExpandWidth(true));
        Event e = Event.current;
        bool hover = row.Contains(e.mousePosition);

        if (e.type == EventType.MouseDown && e.button == 0 && hover)
        {
            Value = !Value;
            e.Use();
        }

        if (e.type == EventType.Repaint)
        {
            St.Row.Draw(row, GUIContent.none, hover, false, false, false);

            float target = Value ? 1f : 0f;
            float t = Mathf.MoveTowards(_anim ?? target, target, Time.unscaledDeltaTime * 10f);
            _anim = t;

            Rect track = new(row.xMax - TrackW - 6f, row.y + (row.height - TrackH) * 0.5f, TrackW, TrackH);
            float knob = TrackH - 6f;
            Rect knobRect = new(Mathf.Lerp(track.x + 3f, track.xMax - 3f - knob, t), track.y + 3f, knob, knob);

            Color previous = GUI.color;
            GUI.color = Color.Lerp(Skin.ToggleOff, Skin.Accent, t);
            St.Pill.Draw(track, false, false, false, false);
            GUI.color = Skin.ToggleKnob;
            GUI.DrawTexture(knobRect, Skin.Circle);
            GUI.color = previous;
        }

        GUI.Label(new Rect(row.x + 6f, row.y, row.width - TrackW - 18f, row.height), Label,
            boldLabel ? St.LabelBold : St.Label);

        return row;
    }
}