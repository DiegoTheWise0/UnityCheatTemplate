using System.Reflection;
using UnityCheatTemplate.Data.Json;
using UnityCheatTemplate.Enums;
using UnityCheatTemplate.Interfaces;
using UnityCheatTemplate.Modules.Menu.Skin;
using UnityCheatTemplate.Modules.Menu.Widgets;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Core;

/// <summary>
/// Main cheat menu UI: a resizable, skinnable window with a custom title bar and wrapping tab strip.
/// Implements both ILoadable and ISingleton interfaces for managed lifecycle and singleton access.
/// </summary>
internal sealed class CheatMenuUI : ILoadable, ISingleton
{
    // Unique-ish id so we never collide with another mod's GUI window (id 0 is very common).
    private const int WindowId = 0x7C4D;

    private bool _loaded;
    private bool _isOpen;

    private CustomInput? _openMenuInput;

    private static List<CheatMenuTab> _allTabs = [];

    /// <summary>Watermark style of the active skin (kept for compatibility with the old field).</summary>
    internal GUIStyle? Style => _loaded ? SkinManager.Current?.Styles?.Watermark : null;

    /// <summary>
    /// The current position and size of the cheat menu window.
    /// </summary>
    internal Rect WindowRect = new(50f, 50f, 650f, 750f);

    private readonly Vector2 _minWindowSize = new(500f, 500f);
    private readonly Vector2 _maxWindowSize = new(1200f, 900f);

    private Vector2? _pendingSize;
    private Vector2 _menuScrollPos;
    private readonly GUIContent _measure = new();

    private readonly TooltipPopup _tooltipPopup = new();
    private readonly TabBarWidget _tabBarWidget = new();

    /// <summary>
    /// Initializes and loads the cheat menu system.
    /// </summary>
    public void Load()
    {
        SkinManager.Initialize();

        _tabBarWidget.Value = 0;
        LoadTabs();
        _loaded = true;
        _openMenuInput = new(VKey.Insert);
        _openMenuInput.KeyDown += UpdateMenuState;
    }

    /// <summary>
    /// Unloads and cleans up the cheat menu system.
    /// </summary>
    public void Unload()
    {
        if (_openMenuInput != null)
        {
            _openMenuInput.KeyDown -= UpdateMenuState;
            _openMenuInput.Dispose();
        }

        _loaded = false;
        _allTabs.Clear();
        SkinManager.Shutdown();
    }

    private void UpdateMenuState()
    {
        _isOpen = !_isOpen;
    }

    /// <summary>
    /// Dynamically loads all CheatMenuTab implementations from the assembly.
    /// </summary>
    private static void LoadTabs()
    {
        try
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            Type[] allTypes = assembly.GetTypes();
            List<Type> tabTypes = [.. allTypes
                .Where(type =>
                    !type.IsAbstract &&
                    typeof(CheatMenuTab).IsAssignableFrom(type))];

            foreach (Type tabType in tabTypes)
            {
                try
                {
                    CheatMenuTab tabInstance = (CheatMenuTab)Activator.CreateInstance(tabType);
                    _allTabs.Add(tabInstance);
                }
                catch (Exception ex)
                {
                    CheatLogger.Error($"Failed to create instance of {tabType.Name}: {ex}");
                }
            }

            _allTabs = _allTabs.OrderBy(tab => tab.TabIndex).ToList();
        }
        catch (Exception ex)
        {
            CheatLogger.Error($"Failed to load tabs: {ex}");
        }
    }

    /// <summary>
    /// Renders the cheat menu GUI elements.
    /// </summary>
    internal void OnGUI()
    {
        if (!_loaded) return;

        SkinManager.BeginFrame();

        MenuSkin skin = SkinManager.Current;
        if (!skin.EnsureBuilt()) return;

        GUISkin previousSkin = GUI.skin;
        Color previousColor = GUI.color;
        Color previousBackground = GUI.backgroundColor;
        Color previousContent = GUI.contentColor;

        GUI.skin = skin.GUISkin;
        GUI.color = Color.white;
        GUI.backgroundColor = Color.white;
        GUI.contentColor = Color.white;

        try
        {
            DrawWatermark(skin.Styles!);

            if (!_isOpen) return;

            Cursor.visible = true;

            WindowRect.width = Mathf.Clamp(WindowRect.width, _minWindowSize.x, _maxWindowSize.x);
            WindowRect.height = Mathf.Clamp(WindowRect.height, _minWindowSize.y, _maxWindowSize.y);

            WindowRect.x = Mathf.Clamp(WindowRect.x, 0, Screen.width - 50);
            WindowRect.y = Mathf.Clamp(WindowRect.y, 0, Screen.height - 50);

            WindowRect = GUILayout.Window(
                WindowId,
                WindowRect,
                MenuContent,
                string.Empty,
                GUILayout.Width(WindowRect.width),
                GUILayout.Height(WindowRect.height)
            );

            if (_pendingSize is { } size)
            {
                WindowRect.width = size.x;
                WindowRect.height = size.y;
                _pendingSize = null;
            }
        }
        finally
        {
            GUI.skin = previousSkin;
            GUI.color = previousColor;
            GUI.backgroundColor = previousBackground;
            GUI.contentColor = previousContent;
        }
    }

    /// <summary>
    /// Draws the cheat watermark in the corner of the screen.
    /// </summary>
    private void DrawWatermark(SkinStyles st)
    {
        string watermark = $"{CheatInfo.Name} | v{CheatInfo.Version}";
        if (!_isOpen)
            watermark += " | Press INSERT";

        Rect rect = new(10f, 6f, 500f, 22f);

        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), watermark, st.Watermark);

        GUI.color = Color.white;
        GUI.Label(rect, watermark, st.Watermark);
    }

    /// <summary>
    /// Renders the main menu content: title bar, tabs and the current tab.
    /// </summary>
    /// <param name="windowID">The Unity GUI window identifier.</param>
    private void MenuContent(int windowID)
    {
        MenuSkin skin = SkinManager.Current;
        SkinStyles st = skin.Styles!;

        // Snapshot the tab for this event: clicking a tab changes _currentTab, but the controls
        // drawn below must stay identical between Layout and the click event to keep IMGUI happy.
        uint shownTab = _tabBarWidget.Value;

        DrawTitleBar(skin, st);

        GUILayout.BeginVertical(st.Body);

        DrawTabs();
        UIWidgets.DrawDivider(1f, null, 4);

        _menuScrollPos = GUILayout.BeginScrollView(_menuScrollPos,
            GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        TooltipPopup.ResetTooltip();

        CheatMenuTab? currentTab = _allTabs.FirstOrDefault(tab => tab.TabIndex == shownTab);
        GUILayout.BeginVertical(st.Content);

        if (currentTab != null)
        {
            currentTab.OnGUI();
        }
        else
        {
            _tabBarWidget.Value = 0;
            GUILayout.Label("No tab selected", st.LabelDim);
        }

        GUILayout.EndVertical();
        GUILayout.EndScrollView();
        GUILayout.EndVertical();

        DrawResizeGrip(skin);
        _tooltipPopup.Draw(WindowRect.size);
    }

    private void DrawTitleBar(MenuSkin skin, SkinStyles st)
    {
        Rect bar = GUILayoutUtility.GetRect(0f, skin.TitleBarHeight, GUILayout.ExpandWidth(true));

        _measure.text = CheatInfo.Name;
        float titleWidth = st.Title.CalcSize(_measure).x;

        GUI.Label(new Rect(bar.x + 14f, bar.y, titleWidth + 4f, bar.height), CheatInfo.Name, st.Title);
        GUI.Label(new Rect(bar.x + 14f + titleWidth + 8f, bar.y + 1f, 120f, bar.height), $"v{CheatInfo.Version}", st.Version);

        Rect close = new(bar.xMax - 32f, bar.y + (bar.height - 24f) * 0.5f, 24f, 24f);
        if (GUI.Button(close, "×", st.IconButton))
            _isOpen = false;

        UIWidgets.DrawDivider(1.5f, skin.Accent, 0);

        // drag only by the title bar, leaving the close button clickable
        GUI.DragWindow(new Rect(0f, 0f, WindowRect.width - 40f, skin.TitleBarHeight));
    }

    /// <summary>
    /// Draws the tab strip, wrapping onto extra rows instead of scrolling when there are many tabs.
    /// </summary>
    private void DrawTabs()
    {
        _tabBarWidget.Tabs = _allTabs;
        _tabBarWidget.MaxWidth = WindowRect.width - 24f;
        _tabBarWidget.Draw();
    }

    /// <summary>
    /// Resize grip in the bottom-right corner, handled inside the window so the window cannot swallow its events.
    /// </summary>
    private void DrawResizeGrip(MenuSkin skin)
    {
        Rect grip = new(WindowRect.width - 20f, WindowRect.height - 20f, 20f, 20f);
        int id = GUIUtility.GetControlID(FocusType.Passive);
        Event e = Event.current;

        switch (e.GetTypeForControl(id))
        {
            case EventType.MouseDown when e.button == 0 && grip.Contains(e.mousePosition):
                GUIUtility.hotControl = id;
                e.Use();
                break;

            case EventType.MouseDrag when GUIUtility.hotControl == id:
                _pendingSize = new Vector2(
                    Mathf.Clamp(e.mousePosition.x, _minWindowSize.x, _maxWindowSize.x),
                    Mathf.Clamp(e.mousePosition.y, _minWindowSize.y, _maxWindowSize.y));
                e.Use();
                break;

            case EventType.MouseUp when GUIUtility.hotControl == id:
                GUIUtility.hotControl = 0;
                e.Use();
                break;
        }

        if (e.type == EventType.Repaint)
        {
            Color previous = GUI.color;
            Color dot = skin.TextDim;
            dot.a = grip.Contains(e.mousePosition) || GUIUtility.hotControl == id ? 1f : 0.55f;
            GUI.color = dot;

            // little triangle of dots
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    GUI.DrawTexture(
                        new Rect(grip.xMax - 6f - j * 4f, grip.yMax - 6f - (i - j) * 4f, 2f, 2f),
                        Texture2D.whiteTexture);
                }
            }

            GUI.color = previous;
        }
    }
}