using UnityCheatTemplate.Modules.Menu.Core;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// An always-open, full-height list widget.
/// The <see cref="MenuWidget{T}.Value"/> is the selected index.
/// </summary>
/// <param name="label">The text label displayed above the list.</param>
/// <param name="options">The selectable options shown in the list.</param>
/// <param name="tooltip">The tooltip text shown when hovering over this widget.</param>
/// <param name="width">The width of the list box in pixels.</param>
internal sealed class ListBoxWidget(string label, string[] options, string tooltip = "", float width = 150) : MenuWidget<int>(label, tooltip)
{
    /// <summary>
    /// Scroll position of the list.
    /// </summary>
    private Vector2 _scroll;

    /// <summary>
    /// Gets or sets the selectable options shown in the list.
    /// </summary>
    internal string[] Options { get; set; } = options;

    /// <summary>
    /// Clamps the selected index into the valid range for the current options.
    /// </summary>
    protected override void Validate() => Value = Mathf.Clamp(Value, 0, Mathf.Max(0, Options.Length - 1));

    /// <summary>
    /// Draws the list box with a scrollable column of option buttons.
    /// </summary>
    /// <returns>
    /// The list box rectangle, used as the tooltip hover area.
    /// </returns>
    protected override Rect OnDraw()
    {
        GUILayout.BeginVertical(St.Control, GUILayout.Width(width), GUILayout.ExpandHeight(true));

        if (!string.IsNullOrEmpty(Label))
            GUILayout.Label(Label, St.LabelDim);

        _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandHeight(true));

        for (int i = 0; i < Options.Length; i++)
        {
            if (GUILayout.Button(Options[i], i == Value ? St.DropdownItemOn : St.DropdownItem))
                Value = i;
        }

        GUILayout.EndScrollView();
        GUILayout.EndVertical();

        return GUILayoutUtility.GetLastRect();
    }
}