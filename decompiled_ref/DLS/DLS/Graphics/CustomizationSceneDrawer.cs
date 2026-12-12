using DLS.Game;
using Seb.Types;
using UnityEngine;

namespace DLS.Graphics;

public static class CustomizationSceneDrawer
{
	private enum DisplayInteractState
	{
		None,
		Moving,
		Placing,
		Scaling
	}

	private static Vector2Int selectedChipResizeDir;

	private static Vector2 chipResizeMouseStartPos;

	private static Vector2 chipResizeStartSize;

	private static DisplayInteractState displayInteractState;

	public static DisplayInstance SelectedDisplay;

	private static DisplayInstance DisplayUnderMouse;

	private static Vector2 displayMoveMouseOffset;

	private static Vector2 mouseDownPos;

	private static Vector2 displayPosInitial;

	private static float displayScaleInitial;

	private static SubChipInstance CustomizeChip => null;

	public static bool IsPlacingDisplay => false;

	public static void DrawCustomizationScene()
	{
	}

	private static void HandleKeyboardShortcuts()
	{
	}

	public static void StartPlacingDisplay(SubChipInstance subChipToDisplay)
	{
	}

	public static void OnCustomizationMenuClosed()
	{
	}

	public static void OnCustomizationMenuOpened()
	{
	}

	private static void HandleDisplayScaling()
	{
	}

	private static void HandleDisplayMovement()
	{
	}

	private static void HandleDeleteDisplayUnderMouse()
	{
	}

	private static void HandleDisplaySelection(bool canSelect)
	{
	}

	private static void DrawDisplayBoundsIndicators(Bounds2D bounds, Color col)
	{
	}

	private static void DrawClosestCornerDisplayBoundsIndicator(Bounds2D bounds, Vector2 point, Color col)
	{
	}

	private static void DrawPlacementCornerIndicator(Vector2 corner, Vector2 dirA, Vector2 dirB, Color col)
	{
	}

	private static bool HandleChipResizing(SubChipInstance chip)
	{
		return false;
	}

	public static void Reset()
	{
	}
}
