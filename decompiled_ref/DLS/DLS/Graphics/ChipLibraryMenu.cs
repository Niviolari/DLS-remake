using System.Collections.Generic;
using DLS.Description;
using DLS.Game;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class ChipLibraryMenu
{
	private static readonly UIHandle ID_CollectionsScrollbar;

	private static readonly UIHandle ID_StarredScrollbar;

	private static readonly UIHandle ID_NameInput;

	private static readonly string[] buttonNames_moveSingleStep;

	private static readonly string[] buttonNames_jump;

	private static readonly string[] buttonNames_chipAction;

	private static readonly string[] buttonNames_collectionRenameOrDelete;

	private static readonly string[][] buttonName_starUnstar;

	private static readonly bool[] interactableStates_renameDelete;

	private static readonly bool[] interactableStates_move;

	private static readonly bool[] interactableStates_starredList;

	private static readonly bool[] interactable_chipActionButtons;

	private static readonly UI.ScrollViewDrawElementFunc drawCollectionEntry;

	private static readonly UI.ScrollViewDrawElementFunc drawStarredEntry;

	private static int selectedCollectionIndex;

	private static int selectedChipInCollectionIndex;

	private static int selectedStarredItemIndex;

	private static bool creatingNewCollection;

	private static bool renamingCollection;

	private static bool isConfirmingChipDeletion;

	private static bool isConfirmingCollectionDeletion;

	private static string deleteConfirmMessage;

	private static Color deleteConfirmMessageCol;

	private static bool isScrolling;

	private static string chipToOpenName;

	private static bool wasOpenedThisFrame;

	private static readonly Color deleteColWarningHigh;

	private static readonly Color deleteColWarningMedium;

	private static ChipCollection lastAutoOpenedCollection;

	private static List<ChipCollection> collections => null;

	private static Project project => null;

	public static void DrawMenu()
	{
	}

	private static void ResetPopupState()
	{
	}

	private static void DrawPanelHeader(string text, Vector2 topLeft, float width)
	{
	}

	private static void DrawStarredPanel(Vector2 topLeft, Vector2 size)
	{
	}

	private static void DrawStarredEntry(Vector2 topLeft, float width, int index, bool isLayoutPass)
	{
	}

	private static void DrawCollectionsPanel(Vector2 topLeft, Vector2 size)
	{
	}

	private static void DrawCollectionEntry(Vector2 topLeft, float width, int collectionIndex, bool isLayoutPass)
	{
	}

	private static void DrawSelectedItemPanel(Vector2 topLeft, Vector2 size)
	{
	}

	public static void OnMenuOpened()
	{
	}

	public static void Reset()
	{
	}

	private static void DeleteSelectedCollection()
	{
	}

	private static ChipCollection GetDefaultCollection()
	{
		return null;
	}

	private static bool ValidateCollectionNameInput(string name)
	{
		return false;
	}

	private static bool IsValidCollectionName(string name)
	{
		return false;
	}

	private static ButtonTheme GetButtonTheme(bool isCollection, bool isSelected)
	{
		return default;
	}

	private static void OpenChipIfConfirmed(bool confirm)
	{
	}

	private static void ExitLibrary()
	{
	}

	private static (string, bool) CreateDeleteConfirmationMessage(string chipName)
	{
		return default;
	}
}
