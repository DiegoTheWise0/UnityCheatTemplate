using UnityCheatTemplate.Data.Json;
using UnityCheatTemplate.Modules.Menu.Core;
using UnityCheatTemplate.Modules.Menu.Skin;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// Stateless widget and layout helpers for the cheat menu, drawn from the active <see cref="MenuSkin"/>.
/// Anything that holds a value is a <see cref="MenuWidget"/> class instead.
/// </summary>
internal static class UIWidgets
{
    /// <summary>
    /// Gets the active menu skin.
    /// </summary>
    private static MenuSkin Skin => SkinManager.Current;

    /// <summary>
    /// Gets the styles associated with the active menu skin.
    /// </summary>
    private static SkinStyles St => SkinManager.Current.Styles!;

    /// <summary>
    /// Cache of style variants keyed by base style, font size, and alignment.
    /// Cleared whenever the skin changes.
    /// </summary>
    private static readonly Dictionary<(GUIStyle, int, TextAnchor), GUIStyle> _variants = new();

    /// <summary>
    /// Static constructor that clears the style variant cache when the skin changes.
    /// </summary>
    static UIWidgets()
    {
        SkinManager.SkinChanged += _ => _variants.Clear();
    }

    /// <summary>
    /// Begins a horizontal layout group.
    /// </summary>
    /// <param name="style">"box" = skin card, "" = no style, anything else = a named style of the skin.</param>
    /// <param name="spacing">Optional leading space in pixels.</param>
    internal static void DrawBeginHorizontal(string style = "", float spacing = 0)
    {
        GUILayout.BeginHorizontal(style != "" ? style : GUIStyle.none);
        if (spacing > 0) GUILayout.Space(spacing);
    }

    /// <summary>
    /// Ends a horizontal layout group.
    /// </summary>
    /// <param name="spacing">Optional trailing space in pixels.</param>
    internal static void DrawEndHorizontal(float spacing = 0)
    {
        if (spacing > 0) GUILayout.Space(spacing);
        GUILayout.EndHorizontal();
    }

    /// <summary>
    /// Begins a vertical layout group.
    /// </summary>
    /// <param name="style">"box" = skin card, "" = no style, anything else = a named style of the skin.</param>
    /// <param name="spacing">Optional leading space in pixels.</param>
    internal static void DrawBeginVertical(string style = "box", float spacing = 0)
    {
        GUILayout.BeginVertical(style != "" ? style : GUIStyle.none);
        if (spacing > 0) GUILayout.Space(spacing);
    }

    /// <summary>
    /// Ends a vertical layout group.
    /// </summary>
    /// <param name="spacing">Optional trailing space in pixels.</param>
    internal static void DrawEndVertical(float spacing = 0)
    {
        if (spacing > 0) GUILayout.Space(spacing);
        GUILayout.EndVertical();
    }

    /// <summary>
    /// Starts a titled card.
    /// Close it with <see cref="DrawEndSection"/>.
    /// </summary>
    /// <param name="title">The card title; if empty, no title is drawn.</param>
    internal static void DrawBeginSection(string title)
    {
        GUILayout.BeginVertical(St.Card);
        if (!string.IsNullOrEmpty(title))
        {
            GUILayout.Label(title, St.CardTitle);
            DrawDivider(1f, null, 3);
        }
    }

    /// <summary>
    /// Closes a card opened with <see cref="DrawBeginSection"/>.
    /// </summary>
    internal static void DrawEndSection() => GUILayout.EndVertical();

    /// <summary>
    /// Adds vertical space.
    /// </summary>
    /// <param name="height">The height of the space in pixels.</param>
    internal static void DrawSpacer(float height = 10) => GUILayout.Space(height);

    /// <summary>
    /// Adds vertical spacing between elements.
    /// </summary>
    /// <param name="spacing">The spacing in pixels.</param>
    internal static void DrawSeparator(float spacing = 5) => GUILayout.Space(spacing);

    /// <summary>
    /// Draws a button centered horizontally within its parent.
    /// </summary>
    /// <param name="label">The button label.</param>
    /// <param name="width">The button width in pixels.</param>
    /// <param name="height">The button height in pixels.</param>
    /// <returns>
    /// True if the button was clicked.
    /// </returns>
    internal static bool DrawCenteredButton(string label, float width = 120, float height = 25)
    {
        DrawBeginHorizontal();
        GUILayout.FlexibleSpace();
        bool clicked = GUILayout.Button(label, St.Button, GUILayout.Width(width), GUILayout.Height(height));
        GUILayout.FlexibleSpace();
        DrawEndHorizontal();
        return clicked;
    }

    /// <summary>
    /// Draws a horizontal divider line with spacing above and below.
    /// </summary>
    /// <param name="thickness">The thickness of the line in pixels.</param>
    /// <param name="color">Optional override color; defaults to the skin divider color.</param>
    /// <param name="spacing">The spacing above and below the line in pixels.</param>
    internal static void DrawDivider(float thickness = 2f, Color? color = null, float spacing = 10)
    {
        GUILayout.Space(spacing);
        Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(thickness));

        if (Event.current.type == EventType.Repaint)
        {
            Color previous = GUI.color;
            GUI.color = color ?? Skin.Divider;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        GUILayout.Space(spacing);
    }

    /// <summary>
    /// Gets or creates a cached style variant with the given font size and alignment.
    /// </summary>
    /// <param name="baseStyle">The base style to copy.</param>
    /// <param name="fontSize">The font size for the variant.</param>
    /// <param name="alignment">The text alignment for the variant.</param>
    /// <returns>
    /// A cached <see cref="GUIStyle"/> variant.
    /// </returns>
    private static GUIStyle DrawVariant(GUIStyle baseStyle, int fontSize, TextAnchor alignment)
    {
        var key = (baseStyle, fontSize, alignment);
        if (!_variants.TryGetValue(key, out GUIStyle style))
        {
            style = new GUIStyle(baseStyle) { fontSize = fontSize, alignment = alignment };
            _variants[key] = style;
        }
        return style;
    }

    /// <summary>
    /// Draws a header label with optional font size and alignment overrides.
    /// </summary>
    /// <param name="text">The header text.</param>
    /// <param name="fontSize">The font size; defaults to the skin's header size.</param>
    /// <param name="alignment">The text alignment.</param>
    internal static void DrawHeader(string text, int fontSize = 16, TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        // default arguments use the skin's own header style (its size follows the skin's FontSize)
        GUIStyle style = fontSize == 16 && alignment == TextAnchor.MiddleCenter
            ? St.Header
            : DrawVariant(St.Header, fontSize, alignment);

        DrawSpacer(6);
        GUILayout.Label(text, style);
        DrawSpacer(2);
    }

    /// <summary>
    /// Draws a subheader label with optional font size and alignment overrides.
    /// </summary>
    /// <param name="text">The subheader text.</param>
    /// <param name="fontSize">The font size; defaults to the skin's subheader size.</param>
    /// <param name="alignment">The text alignment.</param>
    internal static void DrawSubheader(string text, int fontSize = 12, TextAnchor alignment = TextAnchor.MiddleLeft)
    {
        GUIStyle style = fontSize == 12 && alignment == TextAnchor.MiddleLeft
            ? St.Subheader
            : DrawVariant(St.Subheader, fontSize, alignment);

        DrawSpacer(4);
        GUILayout.Label(text, style);
        DrawSpacer(1);
    }

    /// <summary>
    /// Draws a button with a tooltip and invokes a callback when clicked.
    /// </summary>
    /// <param name="label">The button label.</param>
    /// <param name="tooltip">The tooltip text shown when hovering over the button.</param>
    /// <param name="callback">The action invoked when the button is clicked.</param>
    /// <param name="width">The button width in pixels (ignored when <paramref name="expand"/> is true).</param>
    /// <param name="height">The button height in pixels.</param>
    /// <param name="expand">When true, the button expands to fill available width.</param>
    /// <param name="accent">When true, renders the button using the accent style.</param>
    internal static void DrawButton(string label, string tooltip, Action callback, float width = 120, float height = 25, bool expand = false, bool accent = false)
    {
        if (GUILayout.Button(label, accent ? St.ButtonAccent : St.Button,
                expand ? GUILayout.ExpandWidth(true) : GUILayout.Width(width), GUILayout.Height(height)))
        {
            callback.Invoke();
        }

        TooltipPopup.UpdateTooltip(tooltip, GUILayoutUtility.GetLastRect());
    }

    /// <summary>
    /// Creates a solid-color texture.
    /// </summary>
    /// <param name="width">The texture width in pixels.</param>
    /// <param name="height">The texture height in pixels.</param>
    /// <param name="color">The fill color.</param>
    /// <returns>
    /// A newly created <see cref="Texture2D"/>.
    /// </returns>
    internal static Texture2D CreateSolidTexture(int width, int height, Color color)
    {
        Texture2D texture = new(width, height);
        Color[] pixels = new Color[width * height];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = color;

        texture.SetPixels(pixels);
        texture.Apply();
        return texture;
    }

    /// <summary>
    /// Creates a two-color gradient texture.
    /// </summary>
    /// <param name="width">The texture width in pixels.</param>
    /// <param name="height">The texture height in pixels.</param>
    /// <param name="startColor">The gradient start color.</param>
    /// <param name="endColor">The gradient end color.</param>
    /// <param name="horizontal">When true, the gradient runs left-to-right; otherwise top-to-bottom.</param>
    /// <returns>
    /// A newly created <see cref="Texture2D"/>.
    /// </returns>
    internal static Texture2D CreateGradientTexture(int width, int height, Color startColor, Color endColor, bool horizontal = true)
    {
        Texture2D texture = new(width, height);
        Color[] pixels = new Color[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float t = horizontal ? (float)x / Mathf.Max(1, width - 1) : (float)y / Mathf.Max(1, height - 1);
                pixels[y * width + x] = Color.Lerp(startColor, endColor, t);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        return texture;
    }
}