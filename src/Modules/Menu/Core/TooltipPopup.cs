using UnityCheatTemplate.Data.Json;
using UnityCheatTemplate.Modules.Menu.Skin;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Core;

/// <summary>
/// Themed tooltip popup that follows the mouse cursor.
/// Call <see cref="Draw"/> last inside the window GUI function so it renders on top of other controls.
/// </summary>
internal sealed class TooltipPopup
{
    /// <summary>
    /// Gets the tooltip text to display, or <c>null</c> if no tooltip is active.
    /// </summary>
    internal static string? Tooltip { get; private set; }

    /// <summary>
    /// Maximum width of the tooltip box in pixels before text wraps.
    /// </summary>
    private const float MaxWidth = 280f;

    /// <summary>
    /// Minimum distance in pixels to keep the tooltip away from the window edges.
    /// </summary>
    private const float Edge = 6f;

    /// <summary>
    /// Width in pixels of the colored accent bar drawn along the tooltip's left side.
    /// </summary>
    private const float AccentWidth = 3f;

    /// <summary>
    /// Reusable content container for measuring and drawing the tooltip text.
    /// </summary>
    private readonly GUIContent _content = new();

    /// <summary>
    /// The label style this tooltip was last built from, used to detect skin changes.
    /// </summary>
    private GUIStyle? _source;

    /// <summary>
    /// Cached text style configured for tooltip rendering (word wrap, padding, etc.).
    /// </summary>
    private GUIStyle? _text;

    /// <summary>
    /// Clears the current tooltip.
    /// Call at the start of each GUI frame before controls update it.
    /// </summary>
    internal static void ResetTooltip() => Tooltip = null;

    /// <summary>
    /// Updates the active tooltip if the mouse is hovering over the given control rect.
    /// </summary>
    /// <param name="tooltip">The tooltip text to show; empty or <c>null</c> is ignored.</param>
    /// <param name="controlRect">The screen-space rectangle of the control being hovered.</param>
    internal static void UpdateTooltip(string tooltip, Rect controlRect)
    {
        if (!string.IsNullOrEmpty(tooltip) && controlRect.Contains(Event.current.mousePosition))
            Tooltip = tooltip;
    }

    /// <summary>
    /// Draws the tooltip at the mouse position, flipping sides near window edges.
    /// Only renders during <see cref="EventType.Repaint"/> events.
    /// </summary>
    /// <param name="windowSize">The size of the containing window, used for edge clamping.</param>
    internal void Draw(Vector2 windowSize)
    {
        if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(Tooltip))
            return;

        MenuSkin skin = SkinManager.Current;
        SkinStyles st = skin.Styles!;

        // rebuild when the skin changes
        if (_source != st.Label)
        {
            _source = st.Label;
            _text = new GUIStyle(st.Label)
            {
                wordWrap = true,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(12, 10, 6, 6),
                margin = new RectOffset(0, 0, 0, 0),
                fixedWidth = 0f,
                fixedHeight = 0f
            };
        }

        _content.text = Tooltip;

        // measure unwrapped first, so short tips get a snug box
        _text!.wordWrap = false;
        float width = Mathf.Min(Mathf.Ceil(_text.CalcSize(_content).x) + 2f, MaxWidth);
        _text.wordWrap = true;
        float height = Mathf.Ceil(_text.CalcHeight(_content, width));

        // below-right of the cursor, flipping to the other side near an edge
        Vector2 mouse = Event.current.mousePosition;
        float x = mouse.x + 14f;
        float y = mouse.y + 18f;

        if (x + width > windowSize.x - Edge)
            x = mouse.x - width - 8f;

        if (y + height > windowSize.y - Edge)
            y = mouse.y - height - 8f;

        Rect rect = new(Mathf.Max(Edge, x), Mathf.Max(Edge, y), width, height);

        Color previous = GUI.color;

        GUI.color = skin.PanelBorder;
        GUI.DrawTexture(new Rect(rect.x - 1f, rect.y - 1f, rect.width + 2f, rect.height + 2f), Texture2D.whiteTexture);

        GUI.color = Color.white;
        st.Popup.Draw(rect, GUIContent.none, false, false, false, false);

        GUI.color = skin.Accent;
        GUI.DrawTexture(new Rect(rect.x, rect.y, AccentWidth, rect.height), Texture2D.whiteTexture);

        GUI.color = previous;
        GUI.Label(rect, _content, _text);
    }
}