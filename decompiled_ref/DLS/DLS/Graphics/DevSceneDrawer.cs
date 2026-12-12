using System;
using System.Collections.Generic;
using DLS.Game;
using DLS.Simulation;
using Seb.Types;
using UnityEngine;

namespace DLS.Graphics;

public static class DevSceneDrawer
{
	private static readonly List<WireInstance> orderedWires;

	private static readonly Comparison<WireInstance> WireComparison;

	private static ChipInteractionController controller;

	private static bool canEditViewedChip;

	public static void DrawActiveScene()
	{
	}

	private static void DrawWires()
	{
	}

	private static void DrawAllPinNamesAndChipLabels()
	{
	}

	private static void DrawMoveableElements(bool drawSelectedOnly)
	{
	}

	public static void DrawPinLabel(PinInstance pin)
	{
	}

	public static void DrawSubChipLabel(SubChipInstance chip)
	{
	}

	public static void DrawPinDecValue(DevPinInstance pin)
	{
	}

	private static Color GetChipOutlineCol(Color chipCol)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static Color GetChipDisplayBorderCol(Color chipCol)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static void DrawSubChip(SubChipInstance subchip)
	{
	}

	public static void DrawSubchipDisplays(SubChipInstance subchip, SimChip sim = null, bool outOfBoundsDisplay = false)
	{
	}

	public static Bounds2D DrawDisplayWithBackground(DisplayInstance display, Vector2 pos, SubChipInstance rootChip, SimChip sim = null)
	{
		return default;
	}

	public static Bounds2D DrawDisplay(DisplayInstance display, Vector2 posParent, float parentScale, SubChipInstance rootChip, SimChip sim = null)
	{
		return default;
	}

	public static Vector2 CalculateChipNameBounds(string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Bounds2D DrawDisplay_RGB(Vector2 centre, float scale, SimChip simSource)
	{
		return default;
	}

	public static Bounds2D DrawDisplay_Dot(Vector2 centre, float scale, SimChip simSource)
	{
		return default;
	}

	public static Bounds2D DrawDisplay_SevenSegment(Vector2 centre, float scale, int A, int B, int C, int D, int E, int F, int G)
	{
		return default;
	}

	public static Bounds2D DrawDisplay_LED(Vector2 centre, float scale, Color col)
	{
		return default;
	}

	public static void DrawDevPin(DevPinInstance devPin)
	{
	}

	public static void Draw1BitDevPin(DevPinInstance devPin)
	{
	}

	public static void DrawMultiBitDevPin(DevPinInstance devPin)
	{
	}

	private static void DrawPinHandle(IInteractable item, Vector2 pos, Vector2 size)
	{
	}

	public static void DrawWire(WireInstance wire)
	{
	}

	private static bool ShouldHighlightWire(WireInstance wire)
	{
		return false;
	}

	private static void DrawSingleBitWire(WireInstance wire)
	{
	}

	private static void DrawMultiBitWire(WireInstance wire)
	{
	}

	private static void DrawWireEditPoints(WireInstance wire)
	{
	}

	private static void DrawPin(PinInstance pin)
	{
	}

	private static void DrawSingleBitPin(PinInstance pin)
	{
	}

	private static void DrawMultiBitPin(PinInstance pin)
	{
	}

	public static void DrawGrid(Color gridCol)
	{
	}

	private static int WireOrderCompare(WireInstance a, WireInstance b)
	{
		return 0;
	}

	private static int WireDrawOrder(WireInstance wire)
	{
		return 0;
	}
}
