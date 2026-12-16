using UnityCheatTemplate.Modules.Menu.Core;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Widgets;

/// <summary>
/// A dropdown widget that lets the user select one option from a string array.
/// Displays the current selection as a button that expands into a scrollable option list.
/// </summary>
/// <param name="label">The text label displayed above the dropdown.</param>
/// <param name="options">The selectable options shown in the dropdown list.</param>
/// <param name="tooltip">The tooltip text shown when hovering over this widget.</param>
internal sealed class DropdownWidget(string label, string[] options, string tooltip = "") : MenuWidget<int>(label, tooltip)
{
    /// <summary>
    /// Whether the option list is currently expanded.
    /// </summary>
    private bool _expanded;

    /// <summary>
    /// Scroll position of the expanded option list.
    /// </summary>
    private Vector2 _scroll;

    /// <summary>
    /// Gets or sets the selectable options shown in the dropdown list.
    /// </summary>
    internal string[] Options { get; set; } = options;

    /// <summary>
    /// Clamps the selected index into the valid range for the current options.
    /// </summary>
    protected override void Validate() => Value = Mathf.Clamp(Value, 0, Mathf.Max(0, Options.Length - 1));

    /// <summary>
    /// Draws the dropdown button and, when expanded, the scrollable option list.
    /// </summary>
    /// <returns>
    /// The dropdown button rectangle, used as the tooltip hover area.
    /// Returns <c>default</c> when there are no options.
    /// </returns>
    protected override Rect OnDraw()
    {
        if (Options.Length == 0) return default;

        GUILayout.BeginVertical(St.Control);

        if (!string.IsNullOrEmpty(Label))
            GUILayout.Label(Label, St.LabelDim);

        if (GUILayout.Button(Options[Value], St.Dropdown, GUILayout.ExpandWidth(true), GUILayout.Height(Skin.ControlHeight)))
            _expanded = !_expanded;

        Rect button = GUILayoutUtility.GetLastRect();
        GUI.Label(new Rect(button.xMax - 26f, button.y, 20f, button.height), _expanded ? "▲" : "▼", St.Arrow);

        if (_expanded)
        {
            GUILayout.BeginVertical(St.Popup);
            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Height(Mathf.Min(Options.Length * 28f, 200f)));

            for (int i = 0; i < Options.Length; i++)
            {
                if (GUILayout.Button(Options[i], i == Value ? St.DropdownItemOn : St.DropdownItem))
                {
                    Value = i;
                    _expanded = false;
                }
            }

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        GUILayout.EndVertical();
        return button;
    }
}