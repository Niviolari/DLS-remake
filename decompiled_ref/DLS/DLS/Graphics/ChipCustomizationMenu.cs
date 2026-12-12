using System;
using DLS.Game;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class ChipCustomizationMenu
{
	private static readonly string[] nameDisplayOptions;

	private static SubChipInstance[] subChipsWithDisplays;

	private static string displayLabelString;

	private static string colHexCodeString;

	private static readonly UIHandle ID_DisplaysScrollView;

	private static readonly UIHandle ID_ColourPicker;

	private static readonly UIHandle ID_ColourHexInput;

	private static readonly UIHandle ID_NameDisplayOptions;

	private static readonly UI.ScrollViewDrawElementFunc drawDisplayScrollEntry;

	private static readonly Func<string, bool> hexStringInputValidator;

	public static void OnMenuOpened()
	{
	}

	public static void DrawMenu()
	{
	}

	private static void DrawDisplayScroll(Vector2 pos, float width, int i, bool isLayoutPass)
	{
	}

	private static void RevertChanges()
	{
	}

	private static void InitUIFromChipDescription()
	{
	}

	private static void UpdateCustomizeDescription()
	{
	}

	private static void UpdateChipColHexStringFromColour(Color col)
	{
	}

	private static void UpdateChipColFromHexString(string hexString)
	{
	}

	private static bool ValidateHexStringInput(string text)
	{
		return false;
	}
}
