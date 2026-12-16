using UnityCheatTemplate.Modules;
using UnityCheatTemplate.Modules.Menu.Skin;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnityCheatTemplate.Data.Json;

/// <summary>
/// Represents a serializable menu skin, including its color palette, layout metrics,
/// and runtime-built Unity GUI resources (styles, textures, and a cloned <see cref="GUISkin"/>).
/// Implements <see cref="JsonFile{T}"/> so a skin can be loaded from and saved to disk as JSON.
/// </summary>
internal sealed class MenuSkin : JsonFile<MenuSkin>
{
    /// <summary>
    /// Display name of the skin. Also used to derive the on-disk file name.
    /// </summary>
    public string Name = "Custom";

    /// <summary>
    /// Author of the skin, or <c>"Built-in"</c> for built-in skins.
    /// </summary>
    public string Author = string.Empty;

    /// <summary>
    /// Background color of the main window.
    /// </summary>
    public Color WindowBg = Hex("#16161c");

    /// <summary>
    /// Border color of the main window.
    /// </summary>
    public Color WindowBorder = Hex("#2c2c38");

    /// <summary>
    /// Background color of panels and cards.
    /// </summary>
    public Color PanelBg = Hex("#1d1d26");

    /// <summary>
    /// Border color of panels and cards.
    /// </summary>
    public Color PanelBorder = Hex("#2a2a36");

    /// <summary>
    /// Primary text color.
    /// </summary>
    public Color Text = Hex("#e8e8f0");

    /// <summary>
    /// Secondary / dimmed text color.
    /// </summary>
    public Color TextDim = Hex("#8d8da0");

    /// <summary>
    /// Text color used on top of accent-colored surfaces.
    /// </summary>
    public Color TextOnAccent = Color.white;

    /// <summary>
    /// Primary accent color.
    /// </summary>
    public Color Accent = Hex("#7c6cff");

    /// <summary>
    /// Accent color used on hover.
    /// </summary>
    public Color AccentHover = Hex("#9486ff");

    /// <summary>
    /// Normal state background color of buttons.
    /// </summary>
    public Color ButtonBg = Hex("#272733");

    /// <summary>
    /// Hover state background color of buttons.
    /// </summary>
    public Color ButtonHover = Hex("#32323f");

    /// <summary>
    /// Active / pressed state background color of buttons.
    /// </summary>
    public Color ButtonActive = Hex("#3b3b4a");

    /// <summary>
    /// Background color of input fields.
    /// </summary>
    public Color Field = Hex("#101015");

    /// <summary>
    /// Border color of input fields.
    /// </summary>
    public Color FieldBorder = Hex("#2c2c38");

    /// <summary>
    /// Background color of a toggle when it is off.
    /// </summary>
    public Color ToggleOff = Hex("#3a3a48");

    /// <summary>
    /// Color of the toggle knob.
    /// </summary>
    public Color ToggleKnob = Color.white;

    /// <summary>
    /// Track color of sliders.
    /// </summary>
    public Color SliderTrack = Hex("#101015");

    /// <summary>
    /// Color of divider lines.
    /// </summary>
    public Color Divider = Hex("#2a2a36");

    /// <summary>
    /// Background color of tooltips.
    /// </summary>
    public Color TooltipBg = Hex("#0d0d11");

    /// <summary>
    /// Text color of tooltips.
    /// </summary>
    public Color TooltipText = Color.white;

    /// <summary>
    /// Corner radius, in pixels, for rounded UI elements.
    /// </summary>
    public int CornerRadius = 6;

    /// <summary>
    /// Border width, in pixels, for outlined UI elements.
    /// </summary>
    public int BorderWidth = 1;

    /// <summary>
    /// Base font size used for labels and controls.
    /// </summary>
    public int FontSize = 12;

    /// <summary>
    /// Default height, in pixels, of standard controls.
    /// </summary>
    public float ControlHeight = 26f;

    /// <summary>
    /// Height, in pixels, of the window title bar.
    /// </summary>
    public float TitleBarHeight = 36f;

    /// <summary>
    /// Runtime-built <see cref="GUISkin"/> for this skin, or <c>null</c> if not yet built.
    /// </summary>
    internal GUISkin? GUISkin { get; private set; }

    /// <summary>
    /// Runtime-built <see cref="SkinStyles"/> bundle, or <c>null</c> if not yet built.
    /// </summary>
    internal SkinStyles? Styles { get; private set; }

    /// <summary>
    /// Shared circular texture used by custom controls (e.g. toggles/sliders).
    /// </summary>
    internal Texture2D? Circle { get; private set; }

    /// <summary>
    /// Textures created by this skin; destroyed on <see cref="Release"/>.
    /// </summary>
    private readonly List<Texture2D> _textures = [];

    /// <summary>
    /// Whether the skin has been successfully built.
    /// </summary>
    private bool _built;

    /// <summary>
    /// Whether the skin needs to be rebuilt because its source values changed.
    /// </summary>
    private bool _dirty;

    /// <summary>
    /// Whether the last build attempt failed; prevents repeated retries until invalidated.
    /// </summary>
    private bool _failed;

    /// <summary>
    /// Directory where skin JSON files are stored, provided by <see cref="DataManager"/>.
    /// </summary>
    internal override string FilePath => DataManager.SkinDirectory;

    /// <summary>
    /// File name derived from <see cref="Name"/>, with invalid path characters
    /// replaced by underscores, ending in <c>.json</c>.
    /// </summary>
    internal override string FileName => string.Join("_", Name.Split(Path.GetInvalidFileNameChars())) + ".json";

    /// <summary>
    /// Converts a hexadecimal color string (e.g. <c>#rrggbb</c> or <c>#rrggbbaa</c>) into a <see cref="Color"/>.
    /// Returns magenta when parsing fails.
    /// </summary>
    /// <param name="hex">Hex color string, with leading <c>#</c>.</param>
    /// <returns>The parsed color, or magenta on failure.</returns>
    internal static Color Hex(string hex) =>
        ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

    /// <summary>
    /// Creates a built-in dark skin with the specified name and accent color.
    /// </summary>
    /// <param name="name">Display name of the skin.</param>
    /// <param name="accent">Accent color.</param>
    /// <returns>A new dark <see cref="MenuSkin"/>.</returns>
    internal static MenuSkin Dark(string name, Color accent) => new()
    {
        Name = name,
        Author = "Built-in",
        Accent = accent,
        AccentHover = Color.Lerp(accent, Color.white, 0.2f)
    };

    /// <summary>
    /// Creates a built-in light skin with the specified name and accent color.
    /// </summary>
    /// <param name="name">Display name of the skin.</param>
    /// <param name="accent">Accent color.</param>
    /// <returns>A new light <see cref="MenuSkin"/>.</returns>
    internal static MenuSkin Light(string name, Color accent) => new()
    {
        Name = name,
        Author = "Built-in",
        WindowBg = Hex("#f4f4f8"),
        WindowBorder = Hex("#cfcfdc"),
        PanelBg = Hex("#ffffff"),
        PanelBorder = Hex("#dcdce6"),
        Text = Hex("#1c1c24"),
        TextDim = Hex("#6b6b7e"),
        Accent = accent,
        AccentHover = Color.Lerp(accent, Color.white, 0.2f),
        ButtonBg = Hex("#ececf3"),
        ButtonHover = Hex("#e0e0ea"),
        ButtonActive = Hex("#d2d2df"),
        Field = Hex("#ffffff"),
        FieldBorder = Hex("#cfcfdc"),
        ToggleOff = Hex("#c4c4d2"),
        SliderTrack = Hex("#dcdce6"),
        Divider = Hex("#dcdce6"),
        TooltipBg = Hex("#1c1c24")
    };

    /// <summary>
    /// Serializes this skin to a pretty-printed JSON string.
    /// </summary>
    /// <returns>JSON representation of this skin.</returns>
    internal string ToJson() => JsonUtility.ToJson(this, true);

    /// <summary>
    /// Deserializes a <see cref="MenuSkin"/> from a JSON string.
    /// </summary>
    /// <param name="json">JSON representation of a skin.</param>
    /// <returns>The deserialized skin, or <c>null</c> if deserialization fails.</returns>
    internal static MenuSkin? FromJson(string json) => JsonUtility.FromJson<MenuSkin>(json);

    /// <summary>
    /// Creates a deep copy of this skin with a new name.
    /// </summary>
    /// <param name="newName">Name to assign to the clone.</param>
    /// <returns>A new <see cref="MenuSkin"/> with all serialized fields copied.</returns>
    internal MenuSkin Clone(string newName)
    {
        MenuSkin copy = FromJson(ToJson())!;
        copy.Name = newName;
        return copy;
    }

    /// <summary>
    /// Marks the skin as needing to be rebuilt on the next <see cref="EnsureBuilt"/> call.
    /// Clears any previous failure state so a rebuild will be attempted.
    /// </summary>
    internal void Invalidate()
    {
        _dirty = true;
        _failed = false;
    }

    /// <summary>
    /// Ensures the skin's runtime resources are built and up to date.
    /// Rebuilds when invalidated; returns <c>false</c> if a previous build failed.
    /// </summary>
    /// <returns><c>true</c> if the skin is built and usable; otherwise <c>false</c>.</returns>
    internal bool EnsureBuilt()
    {
        if (_built && !_dirty) return true;
        if (_failed) return false;

        try
        {
            Build();
            return true;
        }
        catch (Exception ex)
        {
            _failed = true;
            Release();
            CheatLogger.Error($"Failed to build skin '{Name}': {ex}");
            return false;
        }
    }

    /// <summary>
    /// Releases all runtime resources (textures, <see cref="GUISkin"/>, styles) owned by this skin
    /// and resets build state.
    /// </summary>
    internal void Release()
    {
        foreach (Texture2D tex in _textures)
            if (tex) Object.Destroy(tex);
        _textures.Clear();

        if (GUISkin) Object.Destroy(GUISkin);

        GUISkin = null;
        Styles = null;
        Circle = null;
        _built = false;
        _dirty = false;
    }

    /// <summary>
    /// Represents a nine-slice texture and its slice size.
    /// </summary>
    private sealed class Nine
    {
        /// <summary>
        /// The generated texture.
        /// </summary>
        internal Texture2D Tex = null!;

        /// <summary>
        /// Border/slice size in pixels on each edge.
        /// </summary>
        internal int Slice;
    }

    /// <summary>Creates a uniform <see cref="RectOffset"/> with the given value on all four sides.</summary>
    /// <param name="n">Padding/border value in pixels.</param>
    /// <returns>A <see cref="RectOffset"/> with <paramref name="n"/> on all sides.</returns>
    private static RectOffset Sl(int n) => new(n, n, n, n);

    /// <summary>
    /// Generates a rounded-rectangle nine-slice texture with a fill color and optional border.
    /// </summary>
    /// <param name="fill">Interior fill color.</param>
    /// <param name="border">Border color (ignored when <paramref name="borderWidth"/> is 0).</param>
    /// <param name="radius">Corner radius in pixels.</param>
    /// <param name="borderWidth">Border width in pixels.</param>
    /// <returns>A <see cref="Nine"/> containing the generated texture and its slice size.</returns>
    private Nine Make(Color fill, Color border, int radius, int borderWidth)
    {
        int slice = Mathf.Max(radius, borderWidth + 1);
        int size = slice * 2 + 2;

        Texture2D tex = new(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };

        Color[] pixels = new Color[size * size];
        float half = size * 0.5f;
        float inner = half - radius;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x + 0.5f - half) - inner;
                float dy = Mathf.Abs(y + 0.5f - half) - inner;
                float dist = new Vector2(Mathf.Max(dx, 0f), Mathf.Max(dy, 0f)).magnitude
                             + Mathf.Min(Mathf.Max(dx, dy), 0f) - radius;

                Color c = fill;
                if (borderWidth > 0)
                    c = Color.Lerp(border, fill, Mathf.Clamp01(0.5f - (dist + borderWidth)));

                c.a *= Mathf.Clamp01(0.5f - dist);
                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(false, true);
        _textures.Add(tex);

        return new Nine { Tex = tex, Slice = slice };
    }

    /// <summary>
    /// Creates a <see cref="GUIStyle"/> backed by the given nine-slice textures for normal/hover/active/focused states.
    /// </summary>
    /// <param name="n">Normal-state nine-slice.</param>
    /// <param name="hover">Hover-state nine-slice (defaults to <paramref name="n"/>).</param>
    /// <param name="active">Active-state nine-slice (defaults to hover, then normal).</param>
    /// <param name="focus">Focused-state nine-slice (defaults to <paramref name="n"/>).</param>
    /// <returns>A configured <see cref="GUIStyle"/>.</returns>
    private static GUIStyle Boxed(Nine n, Nine? hover = null, Nine? active = null, Nine? focus = null)
    {
        GUIStyle s = new() { border = Sl(n.Slice) };
        SetBg(s.normal, s.onNormal, n);
        SetBg(s.hover, s.onHover, hover ?? n);
        SetBg(s.active, s.onActive, active ?? hover ?? n);
        SetBg(s.focused, s.onFocused, focus ?? n);
        return s;
    }

    /// <summary>Assigns the given nine-slice texture to both a <see cref="GUIStyleState"/> and its on-* counterpart.</summary>
    /// <param name="a">Primary state.</param>
    /// <param name="b">On-* (background) state.</param>
    /// <param name="n">Nine-slice whose texture is applied.</param>
    private static void SetBg(GUIStyleState a, GUIStyleState b, Nine n)
    {
        a.background = n.Tex;
        b.background = n.Tex;
    }

    /// <summary>Sets the text color across all states of a <see cref="GUIStyle"/>.</summary>
    /// <param name="s">Style to modify.</param>
    /// <param name="c">Text color to apply.</param>
    private static void Tint(GUIStyle s, Color c)
    {
        s.normal.textColor = s.hover.textColor = s.active.textColor = s.focused.textColor = c;
        s.onNormal.textColor = s.onHover.textColor = s.onActive.textColor = s.onFocused.textColor = c;
    }

    /// <summary>
    /// Builds all runtime resources for this skin: nine-slice textures, styles, and a cloned <see cref="GUISkin"/>.
    /// Must be called from the Unity main thread.
    /// </summary>
    private void Build()
    {
        Release();

        int r = Mathf.Max(0, CornerRadius);
        int b = Mathf.Max(0, BorderWidth);
        int fs = Mathf.Clamp(FontSize, 8, 32);

        Color clear = new(0f, 0f, 0f, 0f);
        Color pressed = Color.Lerp(Accent, Color.black, 0.2f);
        Color hoverBorder = Color.Lerp(PanelBorder, Accent, 0.6f);
        Color accentSoft = new(Accent.r, Accent.g, Accent.b, 0.28f);

        Nine N(Color fill, Color border, int? radius = null) => Make(fill, border, radius ?? r, b);

        GUIStyle L(int size, FontStyle fontStyle, Color color, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            GUIStyle s = new()
            {
                fontSize = size,
                fontStyle = fontStyle,
                alignment = anchor,
                padding = new RectOffset(2, 2, 2, 2),
                margin = new RectOffset(4, 4, 2, 2)
            };
            Tint(s, color);
            return s;
        }

        GUIStyle ButtonLike(Nine n, Nine h, Nine a, Color text)
        {
            GUIStyle s = Boxed(n, h, a);
            s.alignment = TextAnchor.MiddleCenter;
            s.fontSize = fs;
            s.padding = new RectOffset(12, 12, 5, 5);
            s.margin = new RectOffset(3, 3, 3, 3);
            s.clipping = TextClipping.Clip;
            Tint(s, text);
            return s;
        }

        SkinStyles st = new();

        // ── containers ──
        st.Window = Boxed(N(WindowBg, WindowBorder, r + 2));
        st.Window.padding = new RectOffset(0, 0, 0, 0);
        Tint(st.Window, Text);

        st.Body = new GUIStyle { padding = new RectOffset(12, 12, 6, 16) };
        st.Content = new GUIStyle { padding = new RectOffset(0, 8, 4, 6) };
        st.Control = new GUIStyle { padding = new RectOffset(4, 4, 2, 2) };

        st.Card = Boxed(N(PanelBg, PanelBorder));
        st.Card.padding = new RectOffset(10, 10, 8, 8);
        st.Card.margin = new RectOffset(4, 4, 4, 4);
        Tint(st.Card, Text);

        // ── text ──
        st.Label = L(fs, FontStyle.Normal, Text);
        st.LabelBold = L(fs, FontStyle.Bold, Text);
        st.LabelDim = L(fs, FontStyle.Normal, TextDim);
        st.Value = L(fs, FontStyle.Normal, TextDim, TextAnchor.MiddleRight);
        st.Header = L(fs + 4, FontStyle.Bold, Text, TextAnchor.MiddleCenter);
        st.Subheader = L(fs, FontStyle.Bold, Accent);
        st.CardTitle = L(fs, FontStyle.Bold, Accent);
        st.Title = L(fs + 3, FontStyle.Bold, Text);
        st.Version = L(fs - 1, FontStyle.Normal, TextDim);
        st.Watermark = L(fs, FontStyle.Bold, Accent);
        st.Arrow = L(fs - 2, FontStyle.Normal, TextDim, TextAnchor.MiddleCenter);

        // ── buttons ──
        st.Button = ButtonLike(
            N(ButtonBg, PanelBorder),
            N(ButtonHover, hoverBorder),
            N(ButtonActive, Accent),
            Text);

        st.ButtonAccent = ButtonLike(
            N(Accent, Accent),
            N(AccentHover, AccentHover),
            N(pressed, pressed),
            TextOnAccent);

        st.IconButton = ButtonLike(
            N(clear, clear),
            N(ButtonHover, ButtonHover),
            N(ButtonActive, ButtonActive),
            TextDim);
        st.IconButton.hover.textColor = Text;
        st.IconButton.fontSize = fs + 8;
        st.IconButton.padding = new RectOffset(0, 0, 0, 2);
        st.IconButton.margin = new RectOffset(0, 0, 0, 0);

        st.Tab = ButtonLike(
            N(clear, clear),
            N(ButtonBg, PanelBorder),
            N(ButtonActive, Accent),
            TextDim);
        st.Tab.hover.textColor = Text;
        st.Tab.margin = new RectOffset(2, 2, 2, 2);

        Nine tabOn = N(Accent, Accent);
        st.TabActive = ButtonLike(tabOn, tabOn, tabOn, TextOnAccent);
        st.TabActive.fontStyle = FontStyle.Bold;
        st.TabActive.margin = new RectOffset(2, 2, 2, 2);

        // ── inputs ──
        Nine fieldFocus = N(Field, Accent);
        st.TextField = Boxed(N(Field, FieldBorder), N(Field, hoverBorder), fieldFocus, fieldFocus);
        st.TextField.alignment = TextAnchor.MiddleLeft;
        st.TextField.fontSize = fs;
        st.TextField.padding = new RectOffset(8, 8, 5, 5);
        st.TextField.margin = new RectOffset(4, 4, 3, 3);
        st.TextField.clipping = TextClipping.Clip;
        Tint(st.TextField, Text);

        st.TextArea = new GUIStyle(st.TextField)
        {
            alignment = TextAnchor.UpperLeft,
            wordWrap = true
        };

        // ── dropdown ──
        st.Dropdown = new GUIStyle(st.Button)
        {
            alignment = TextAnchor.MiddleLeft,
            padding = new RectOffset(10, 28, 5, 5)
        };

        st.DropdownItem = Boxed(N(clear, clear), N(ButtonHover, ButtonHover), N(ButtonActive, ButtonActive));
        st.DropdownItem.alignment = TextAnchor.MiddleLeft;
        st.DropdownItem.fontSize = fs;
        st.DropdownItem.padding = new RectOffset(10, 10, 5, 5);
        st.DropdownItem.margin = new RectOffset(0, 0, 1, 1);
        Tint(st.DropdownItem, Text);

        Nine itemOn = N(accentSoft, clear);
        st.DropdownItemOn = new GUIStyle(st.DropdownItem);
        SetBg(st.DropdownItemOn.normal, st.DropdownItemOn.onNormal, itemOn);
        SetBg(st.DropdownItemOn.hover, st.DropdownItemOn.onHover, itemOn);
        SetBg(st.DropdownItemOn.active, st.DropdownItemOn.onActive, itemOn);
        st.DropdownItemOn.border = Sl(itemOn.Slice);
        st.DropdownItemOn.fontStyle = FontStyle.Bold;

        st.Popup = Boxed(N(Field, FieldBorder));
        st.Popup.padding = new RectOffset(4, 4, 4, 4);
        st.Popup.margin = new RectOffset(4, 4, 0, 4);

        // ── row hover / switch / slider parts ──
        Nine rowHover = N(Color.Lerp(PanelBg, ButtonHover, 0.5f), clear);
        st.Row = new GUIStyle { border = Sl(rowHover.Slice) };
        st.Row.hover.background = rowHover.Tex;

        st.Pill = Boxed(Make(Color.white, Color.white, 9, 0));
        st.SliderTrack = Boxed(Make(SliderTrack, SliderTrack, 3, 0));
        st.SliderFill = Boxed(Make(Color.white, Color.white, 3, 0));
        Circle = Make(Color.white, Color.white, 8, 0).Tex;

        // ── tooltip ──
        st.Tooltip = Boxed(N(TooltipBg, Accent));
        st.Tooltip.padding = new RectOffset(8, 8, 5, 5);
        st.Tooltip.fontSize = fs;
        st.Tooltip.wordWrap = true;
        st.Tooltip.alignment = TextAnchor.UpperLeft;
        Tint(st.Tooltip, TooltipText);

        // ── the GUISkin itself (clone of the current one so every style exists) ──
        GUISkin skin = Object.Instantiate(GUI.skin);
        skin.hideFlags = HideFlags.HideAndDontSave;

        skin.window = st.Window;
        skin.box = st.Card;
        skin.label = st.Label;
        skin.button = st.Button;
        skin.textField = st.TextField;
        skin.textArea = st.TextArea;
        skin.scrollView = new GUIStyle();

        Tint(skin.toggle, Text);
        skin.toggle.fontSize = fs;

        // GUILayout.HorizontalSlider (custom widgets in UI.cs draw their own)
        GUIStyle hs = Boxed(Make(SliderTrack, SliderTrack, 4, 0));
        hs.fixedHeight = 8f;
        hs.margin = new RectOffset(4, 4, 6, 6);
        skin.horizontalSlider = hs;

        GUIStyle hst = Boxed(Make(Accent, Accent, 6, 0), Make(AccentHover, AccentHover, 6, 0));
        hst.fixedWidth = 14f;
        hst.fixedHeight = 14f;
        hst.margin = new RectOffset(0, 0, 0, 0);
        skin.horizontalSliderThumb = hst;

        // slim scrollbars
        Nine trackTex = Make(new Color(Field.r, Field.g, Field.b, 0.6f), clear, 4, 0);
        Nine thumbTex = Make(ToggleOff, clear, 4, 0);
        Nine thumbHover = Make(TextDim, clear, 4, 0);

        GUIStyle vTrack = Boxed(trackTex);
        vTrack.fixedWidth = 8f;
        GUIStyle vThumb = Boxed(thumbTex, thumbHover, thumbHover);
        vThumb.fixedWidth = 8f;
        skin.verticalScrollbar = vTrack;
        skin.verticalScrollbarThumb = vThumb;
        skin.verticalScrollbarUpButton = new GUIStyle();
        skin.verticalScrollbarDownButton = new GUIStyle();

        GUIStyle hTrack = Boxed(trackTex);
        hTrack.fixedHeight = 8f;
        GUIStyle hThumb = Boxed(thumbTex, thumbHover, thumbHover);
        hThumb.fixedHeight = 8f;
        skin.horizontalScrollbar = hTrack;
        skin.horizontalScrollbarThumb = hThumb;
        skin.horizontalScrollbarLeftButton = new GUIStyle();
        skin.horizontalScrollbarRightButton = new GUIStyle();

        skin.settings.cursorColor = Accent;
        skin.settings.selectionColor = accentSoft;

        GUISkin = skin;
        Styles = st;
        _built = true;
    }
}