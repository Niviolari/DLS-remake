using System;
using DLS.Description;
using DLS.Game;
using UnityEngine;

namespace DLS.Graphics;

public static class ContextMenu
{
	public readonly struct MenuEntry(string text, Action onPress, Func<bool> isEnabled)
	{
		public readonly string Text = null;

		public readonly Action OnPress = null;

		public readonly Func<bool> IsEnabled = null;
	}

	private static string interactionContextName;

	private static bool bottomBarItemIsCollection;

	private static Vector2 mouseOpenMenuPos;

	private static MenuEntry[] activeContextMenuEntries;

	private static readonly MenuEntry dividerMenuEntry;

	private static bool wasMouseOverMenu;

	private static string contextMenuHeader;

	private static readonly MenuEntry[] pinColEntries;

	private static readonly MenuEntry deleteEntry;

	private static readonly MenuEntry openChipEntry;

	private static readonly MenuEntry labelChipEntry;

	private static readonly MenuEntry[] entries_customSubchip;

	private static readonly MenuEntry[] entries_builtinSubchip;

	private static readonly MenuEntry[] entries_builtinLED;

	private static readonly MenuEntry[] entries_builtinBus;

	private static readonly MenuEntry[] entries_builtinKeySubchip;

	private static readonly MenuEntry[] entries_builtinRomSubchip;

	private static readonly MenuEntry[] entries_builtinPulseChip;

	private static readonly MenuEntry[] entries_subChipOutput;

	private static readonly MenuEntry[] entries_inputDevPin;

	private static readonly MenuEntry[] entries_outputDevPin;

	private static readonly MenuEntry[] entries_wire;

	private static readonly MenuEntry[] entries_bottomBarChip;

	private static readonly MenuEntry[] entries_collectionPopupChip;

	private static readonly MenuEntry[] entries_bottomBarCollection;

	public static bool IsOpen { get; private set; }

	public static IInteractable interactionContext { get; private set; }

	private static string Format(string s)
	{
		return null;
	}

	public static void Update()
	{
	}

	private static void HandleOpenMenuInput()
	{
	}

	private static string CreateWireHeaderString(WireInstance wire)
	{
		return null;
	}

	private static string CreatePinHeaderName(string pinName)
	{
		return null;
	}

	public static void OpenBottomBarContextMenu(string name, bool isCollection, bool isFromInsideCollection)
	{
	}

	private static void SetContextMenuOpen(string header)
	{
	}

	private static void DrawContextMenu(MenuEntry[] menuEntries)
	{
	}

	private static bool IsCustomChip()
	{
		return false;
	}

	private static bool CanEnterViewMode()
	{
		return false;
	}

	private static bool CanLabelChip()
	{
		return false;
	}

	private static void EnterViewMode()
	{
	}

	private static bool CanDelete()
	{
		return false;
	}

	private static bool CanFlipBus()
	{
		return false;
	}

	private static bool CanSetCol()
	{
		return false;
	}

	private static void FlipBus()
	{
	}

	private static void SetCol(PinColour col)
	{
	}

	private static void OpenChipLabelPopup()
	{
	}

	public static void EditWire()
	{
	}

	private static void Delete()
	{
	}

	private static void OpenKeyBindMenu()
	{
	}

	private static void OpenRomEditMenu()
	{
	}

	private static void OpenPulseEditMenu()
	{
	}

	private static bool CanEditCurrentChip()
	{
		return false;
	}

	private static bool CanEditWire()
	{
		return false;
	}

	private static void OpenPinEditMenu()
	{
	}

	private static void OpenChip()
	{
	}

	private static bool CanOpenChip()
	{
		return false;
	}

	public static void Reset()
	{
	}

	public static void CloseContextMenu()
	{
	}

	public static bool HasFocus()
	{
		return false;
	}

	public static void UnstarBottomBarEntry()
	{
	}
}
