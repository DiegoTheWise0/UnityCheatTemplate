using UnityEngine;

namespace UnityCheatTemplate.Modules.Menu.Skin;

/// <summary>
/// Holds the full set of pre-built <see cref="GUIStyle"/> instances used throughout the menu UI.
/// Styles are initialized once during skin setup and shared across all menu components to avoid
/// per-frame allocations and keep the visual look consistent.
/// </summary>
internal sealed class SkinStyles
{
    /// <summary>
    /// Root window background style. Applied to the outermost <c>GUI.Window</c> / menu container
    /// and defines the overall frame, background texture, and border of the menu.
    /// </summary>
    internal GUIStyle Window = null!;

    /// <summary>
    /// Main body container style, typically placed directly inside <see cref="Window"/>.
    /// Provides the outer padding and layout used to hold the menu's primary content regions.
    /// </summary>
    internal GUIStyle Body = null!;

    /// <summary>
    /// Inner content area style used to lay out child controls with padding.
    /// Sits inside <see cref="Body"/> and wraps the actual widgets (cards, labels, tabs, etc.).
    /// </summary>
    internal GUIStyle Content = null!;

    /// <summary>
    /// Generic control container style for grouping related widgets.
    /// Used as a reusable wrapper for rows of controls that need consistent spacing and alignment.
    /// </summary>
    internal GUIStyle Control = null!;

    /// <summary>
    /// Background style for an individual card panel.
    /// Cards group related settings under a single visual surface and typically contain a
    /// <see cref="CardTitle"/> plus a set of rows.
    /// </summary>
    internal GUIStyle Card = null!;

    /// <summary>
    /// Title text style rendered at the top of a <see cref="Card"/>.
    /// Uses a heavier weight and tighter padding than <see cref="Header"/> since it lives
    /// inside a compact card surface.
    /// </summary>
    internal GUIStyle CardTitle = null!;

    /// <summary>
    /// Default label text style. Used for the majority of static text in the menu, such as
    /// setting names and descriptions.
    /// </summary>
    internal GUIStyle Label = null!;

    /// <summary>
    /// Bold variant of <see cref="Label"/> for emphasized text.
    /// Useful for setting names that need to stand out from their descriptions.
    /// </summary>
    internal GUIStyle LabelBold = null!;

    /// <summary>
    /// Dimmed/muted variant of <see cref="Label"/> for secondary or disabled text.
    /// Commonly used for descriptions, hints, or values that are not currently interactive.
    /// </summary>
    internal GUIStyle LabelDim = null!;

    /// <summary>
    /// Style used to display a setting's current value (e.g. a slider readout).
    /// Usually right-aligned or otherwise visually distinct from <see cref="Label"/> so the
    /// value reads as data rather than as a label.
    /// </summary>
    internal GUIStyle Value = null!;

    /// <summary>
    /// Primary header style for section titles.
    /// Larger than <see cref="Label"/> and typically used as the top-level heading inside
    /// a menu page or tab.
    /// </summary>
    internal GUIStyle Header = null!;

    /// <summary>
    /// Secondary header style for sub-section titles.
    /// Slightly smaller than <see cref="Header"/> and used to break a page into logical groups.
    /// </summary>
    internal GUIStyle Subheader = null!;

    /// <summary>
    /// Top-level window title style. Rendered in the menu's title bar and is the largest
    /// text style in the skin.
    /// </summary>
    internal GUIStyle Title = null!;

    /// <summary>
    /// Style for the small version string displayed in the menu.
    /// Typically rendered in the title bar or footer to show the current build/version.
    /// </summary>
    internal GUIStyle Version = null!;

    /// <summary>
    /// Style for the watermark text rendered over the menu.
    /// Used to display a subtle attribution or branding mark behind the main content.
    /// </summary>
    internal GUIStyle Watermark = null!;

    /// <summary>
    /// Style for the collapse/expand arrow glyph used in collapsible sections.
    /// Centered and sized to sit cleanly next to a <see cref="CardTitle"/> or <see cref="Header"/>.
    /// </summary>
    internal GUIStyle Arrow = null!;

    /// <summary>
    /// Default button style. Used for standard actions such as resetting a value or opening
    /// a secondary panel.
    /// </summary>
    internal GUIStyle Button = null!;

    /// <summary>
    /// Accented button style used for primary/confirm actions.
    /// Visually distinct (typically with a highlight color) so users can identify the
    /// recommended or destructive action at a glance.
    /// </summary>
    internal GUIStyle ButtonAccent = null!;

    /// <summary>
    /// Compact button style intended for icon-only buttons.
    /// Removes horizontal padding and uses a square-ish footprint to fit small glyphs.
    /// </summary>
    internal GUIStyle IconButton = null!;

    /// <summary>
    /// Inactive tab header style. Rendered for tabs that are not currently selected.
    /// </summary>
    internal GUIStyle Tab = null!;

    /// <summary>
    /// Active/selected tab header style. Uses a highlight or underline to indicate the
    /// currently selected tab, pairing with <see cref="Tab"/> for the inactive state.
    /// </summary>
    internal GUIStyle TabActive = null!;

    /// <summary>
    /// Single-line text input field style. Used for short text entries such as names or
    /// search boxes.
    /// </summary>
    internal GUIStyle TextField = null!;

    /// <summary>
    /// Multi-line text input area style. Used for longer entries such as descriptions or
    /// script snippets where vertical scrolling may be needed.
    /// </summary>
    internal GUIStyle TextArea = null!;

    /// <summary>
    /// Dropdown header/closed-state style. Represents the control that opens the popup list
    /// and typically displays the currently selected item.
    /// </summary>
    internal GUIStyle Dropdown = null!;

    /// <summary>
    /// Style for an individual dropdown list item in its normal state.
    /// Used inside the popup list rendered with <see cref="Popup"/>.
    /// </summary>
    internal GUIStyle DropdownItem = null!;

    /// <summary>
    /// Style for a dropdown list item in its hovered/selected state.
    /// Visually distinct from <see cref="DropdownItem"/> so the active highlight is obvious.
    /// </summary>
    internal GUIStyle DropdownItemOn = null!;

    /// <summary>
    /// Background style for the dropdown popup list container.
    /// Wraps the list of <see cref="DropdownItem"/> / <see cref="DropdownItemOn"/> entries.
    /// </summary>
    internal GUIStyle Popup = null!;

    /// <summary>
    /// Horizontal row container style used to lay out label/control pairs.
    /// Ensures consistent vertical spacing and alignment between a setting's name and its
    /// input widget.
    /// </summary>
    internal GUIStyle Row = null!;

    /// <summary>
    /// Compact pill-shaped badge style (e.g. status indicators or tags).
    /// Used for small rounded labels that sit inline with other controls.
    /// </summary>
    internal GUIStyle Pill = null!;

    /// <summary>
    /// Background track style for a slider.
    /// Drawn first, then partially covered by <see cref="SliderFill"/> to show the current value.
    /// </summary>
    internal GUIStyle SliderTrack = null!;

    /// <summary>
    /// Fill style drawn over the <see cref="SliderTrack"/> to indicate the current value.
    /// Its width is driven by the slider's normalized value.
    /// </summary>
    internal GUIStyle SliderFill = null!;

    /// <summary>
    /// Style for tooltip popups shown on hover.
    /// Uses a contrasting background so the tooltip remains readable over any menu surface.
    /// </summary>
    internal GUIStyle Tooltip = null!;
}