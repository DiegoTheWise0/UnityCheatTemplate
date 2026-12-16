using UnityCheatTemplate.Modules.Menu.Core;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A wrapping tab strip widget.
/// The <see cref="MenuWidget{T}.Value"/> is the <see cref="CheatMenuTab.TabIndex"/> of the selected tab.
/// </summary>
internal sealed class TabBarWidget() : MenuWidget<uint>("", "")
{
    /// <summary>
    /// Reusable content container used to measure tab label widths.
    /// </summary>
    private readonly GUIContent _measure = new();

    /// <summary>
    /// Gets or sets the tabs displayed in the strip.
    /// </summary>
    internal IReadOnlyList<CheatMenuTab> Tabs { get; set; } = [];

    /// <summary>
    /// Gets or sets the maximum row width in pixels before tabs wrap to a new row.
    /// </summary>
    internal float MaxWidth { get; set; }

    /// <summary>
    /// Draws the tab buttons, wrapping to a new row when the current row would exceed <see cref="MaxWidth"/>.
    /// </summary>
    /// <returns>
    /// Always returns <c>default</c>; the tab strip does not report a tooltip hover area.
    /// </returns>
    protected override Rect OnDraw()
    {
        float x = 0f;

        GUILayout.BeginHorizontal();

        foreach (CheatMenuTab tab in Tabs)
        {
            _measure.text = tab.TabName;
            float width = Mathf.Max(64f, St.Tab.CalcSize(_measure).x + 4f);

            if (x > 0f && x + width > MaxWidth)
            {
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                x = 0f;
            }

            if (GUILayout.Button(tab.TabName, Value == tab.TabIndex ? St.TabActive : St.Tab,
                    GUILayout.Width(width), GUILayout.Height(28f)))
                Value = tab.TabIndex;

            x += width + 6f;
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        return default;
    }
}