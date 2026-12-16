using UnityCheatTemplate.Modules.Menu.Core;
using UnityCheatTemplate.Modules.Menu.Widgets;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Tabs;

/// <inheritdoc />
internal sealed class DebugTab : CheatMenuTab
{
    private Vector2 _scrollPosition = Vector2.zero;

    /// <inheritdoc />
    internal override string TabName => "Debug";

    /// <inheritdoc />
    internal override uint TabIndex => 2;

    /// <inheritdoc />
    internal override void OnGUI()
    {
        UIWidgets.DrawHeader("Console");

        _scrollPosition = GUILayout.BeginScrollView(_scrollPosition, GUILayout.ExpandHeight(true));
        GUILayout.Label(string.Join("\n", CheatLogger.Logs), GUI.skin.textArea);
        GUILayout.EndScrollView();
    }
}