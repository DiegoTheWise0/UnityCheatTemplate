using UnityCheatTemplate.Data.Json;
using UnityCheatTemplate.Modules.Menu.Skin;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Core;

/// <summary>
/// Base of every menu widget.
/// Create widgets once (as fields), then draw them every OnGUI.
/// </summary>
internal abstract class MenuWidget(string label, string tooltip)
{
    /// <summary>
    /// The text label displayed for this widget.
    /// </summary>
    internal string Label { get; set; } = label;

    /// <summary>
    /// The tooltip text shown when hovering over this widget.
    /// </summary>
    internal string Tooltip { get; set; } = tooltip;

    /// <summary>
    /// Gets the active menu skin.
    /// </summary>
    protected static MenuSkin Skin => SkinManager.Current;

    /// <summary>
    /// Gets the styles associated with the active menu skin.
    /// </summary>
    protected static SkinStyles St => SkinManager.Current.Styles!;
}

/// <summary>
/// A widget that owns a value.
/// </summary>
/// <typeparam name="T">The type of value this widget manages.</typeparam>
internal abstract class MenuWidget<T>(string label, string tooltip) : MenuWidget(label, tooltip)
{
    /// <summary>
    /// The current value of the widget.
    /// </summary>
    internal T Value { get; set; } = default!;

    /// <summary>
    /// Called when the user changes the value, not when code sets it.
    /// </summary>
    internal Action<T>? Changed { get; set; }

    /// <summary>
    /// Draws the widget and returns whether the user changed its value.
    /// </summary>
    /// <returns>
    /// True when the user changed the value.
    /// </returns>
    internal bool Draw()
    {
        Validate();
        T previous = Value;

        TooltipPopup.UpdateTooltip(Tooltip, OnDraw());

        if (EqualityComparer<T>.Default.Equals(previous, Value)) return false;
        Changed?.Invoke(Value);
        return true;
    }

    /// <summary>
    /// Brings the value into range before drawing.
    /// </summary>
    protected virtual void Validate() { }

    /// <summary>
    /// Draws the widget.
    /// </summary>
    /// <returns>
    /// The area that shows the tooltip.
    /// </returns>
    protected abstract Rect OnDraw();

    /// <summary>
    /// Draws a draggable bar and returns the new value.
    /// </summary>
    /// <param name="value">The current value of the slider.</param>
    /// <param name="min">The minimum allowed value.</param>
    /// <param name="max">The maximum allowed value.</param>
    /// <param name="fill">Optional override color for the filled portion of the bar.</param>
    /// <param name="integer">When true, snaps the value to whole numbers.</param>
    /// <returns>
    /// The new value after user interaction.
    /// </returns>
    protected static float SliderBar(float value, float min, float max, Color? fill = null, bool integer = false)
    {
        const float pad = 8f;

        Rect r = GUILayoutUtility.GetRect(0f, 20f, GUILayout.ExpandWidth(true));
        int id = GUIUtility.GetControlID(FocusType.Passive);
        Event e = Event.current;
        float x0 = r.x + pad, x1 = r.xMax - pad;

        float FromMouse()
        {
            float v = Mathf.Lerp(min, max, Mathf.InverseLerp(x0, x1, e.mousePosition.x));
            return integer ? Mathf.Round(v) : v;
        }

        switch (e.GetTypeForControl(id))
        {
            case EventType.MouseDown when e.button == 0 && r.Contains(e.mousePosition):
                GUIUtility.hotControl = id;
                value = FromMouse();
                e.Use();
                break;
            case EventType.MouseDrag when GUIUtility.hotControl == id:
                value = FromMouse();
                e.Use();
                break;
            case EventType.MouseUp when GUIUtility.hotControl == id:
                GUIUtility.hotControl = 0;
                e.Use();
                break;
        }

        value = Mathf.Clamp(value, min, max);

        if (e.type == EventType.Repaint)
        {
            Rect track = new(r.x + 2f, r.center.y - 3f, r.width - 4f, 6f);
            float thumbX = Mathf.Lerp(x0, x1, Mathf.InverseLerp(min, max, value));

            St.SliderTrack.Draw(track, false, false, false, false);

            Color previous = GUI.color;
            GUI.color = fill ?? Skin.Accent;
            St.SliderFill.Draw(new Rect(track.x, track.y, Mathf.Max(thumbX - track.x, 6f), track.height), false, false, false, false);
            GUI.DrawTexture(new Rect(thumbX - 7f, r.center.y - 7f, 14f, 14f), Skin.Circle);
            GUI.color = Skin.ToggleKnob;
            GUI.DrawTexture(new Rect(thumbX - 3.5f, r.center.y - 3.5f, 7f, 7f), Skin.Circle);
            GUI.color = previous;
        }

        return value;
    }

    /// <summary>
    /// Draws a header row with the label on the left and the current value on the right.
    /// </summary>
    /// <param name="text">The value text to display on the right side.</param>
    protected void ValueHeader(string text)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(Label, St.Label);
        GUILayout.FlexibleSpace();
        GUILayout.Label(text, St.Value);
        GUILayout.EndHorizontal();
    }
}