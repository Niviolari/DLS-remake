using DLS.Description;
using DLS.Game;
using Seb.Types;
using UnityEngine;

namespace DLS.Graphics;

public static class BottomBarUI
{
	private static readonly string[] menuButtonNames;

	private static float scrollX;

	private static float chipBarTotalWidthLastFrame;

	private static bool isDraggingChipBar;

	private static float mouseDragPrev;

	private static bool closeActiveCollectionMultiModeExit;

	private static int toggleMenuFrame;

	private static int collectionInteractFrame;

	private static ChipCollection activeCollection;

	private static Vector2 collectionPopupBottomLeft;

	private static Bounds2D barBounds_ScreenSpace;

	private static bool MenuButtonsAndShortcutsEnabled => false;

	public static void DrawUI(Project project)
	{
	}

	private static void DrawPopupMenu()
	{
	}

	private static void DrawBottomBar(Project project)
	{
	}

	private static void DrawCollectionsPopup()
	{
	}

	private static int DrawCollectionsPopupPartial(Vector2 bottomLeftCurr, float maxWidth, int startIndex, int count, ref bool openedContextMenu)
	{
		return 0;
	}

	private static ChipCollection GetChipCollectionByName(string name)
	{
		return null;
	}

	private static bool MouseIsOverBar()
	{
		return false;
	}

	private static void ExitToMainMenu()
	{
	}

	private static void OpenSaveMenu()
	{
	}

	private static void OpenSearchMenu()
	{
	}

	private static void OpenLibraryMenu()
	{
	}

	private static void OpenPreferencesMenu()
	{
	}

	private static void CreateNewChip()
	{
	}

	private static void HandleKeyboardShortcuts()
	{
	}

	public static void Reset()
	{
	}
}
