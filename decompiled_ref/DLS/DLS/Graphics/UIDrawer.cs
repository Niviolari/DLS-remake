using DLS.Game;

namespace DLS.Graphics;

public static class UIDrawer
{
	public enum MenuType
	{
		None,
		ChipSave,
		ChipLibrary,
		BottomBarMenuPopup,
		ChipCustomization,
		Preferences,
		PinRename,
		MainMenu,
		RebindKeyChip,
		RomEdit,
		PulseEdit,
		UnsavedChanges,
		Search,
		ChipLabelPopup
	}

	private static MenuType activeMenuOld;

	public static MenuType ActiveMenu { get; private set; }

	public static void Draw()
	{
	}

	private static void DrawAppMenus()
	{
	}

	private static void DrawProjectMenus(Project project)
	{
	}

	public static bool InInputBlockingMenu()
	{
		return false;
	}

	private static void NotifyIfActiveMenuChanged()
	{
	}

	public static void ToggleBottomPopupMenu()
	{
	}

	public static void SetActiveMenu(MenuType type)
	{
	}

	public static void Reset()
	{
	}
}
