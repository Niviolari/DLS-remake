using System;
using DLS.Game;
using Seb.Types;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class RomEditMenu
{
	private enum DataDisplayMode
	{
		DecimalUnsigned,
		DecimalSigned,
		Binary,
		HEX
	}

	private static int ActiveRomDataBitCount;

	private static int RowCount;

	private static UIHandle ID_scrollbar;

	private static UIHandle ID_DataDisplayMode;

	private static int focusedRowIndex;

	private static UIHandle[] IDS_inputRow;

	private static string[] rowNumberStrings;

	private static SubChipInstance romChip;

	private static readonly string[] DataDisplayOptions;

	private static DataDisplayMode[] allDisplayModes;

	private static DataDisplayMode dataDisplayMode;

	private static readonly UI.ScrollViewDrawElementFunc scrollViewDrawElementFunc;

	private static readonly Func<string, bool> inputStringValidator;

	private static Bounds2D scrollViewBounds;

	private static float textPad => 0f;

	private static float height => 0f;

	public static void DrawMenu()
	{
	}

	private static void OnFieldLostFocus(int rowIndex)
	{
	}

	private static string AutoFormatInputString(string input)
	{
		return null;
	}

	private static void CopyAll()
	{
	}

	private static void PasteAll()
	{
	}

	private static void ClearAll()
	{
	}

	private static void ConvertDisplayData(DataDisplayMode modeCurr, DataDisplayMode modeNew)
	{
	}

	private static bool ValidateInputString(string text)
	{
		return false;
	}

	private static string UIntToDisplayString(uint raw, DataDisplayMode displayFormat, int bitCount)
	{
		return null;
	}

	private static uint DisplayStringToUInt(string displayString, DataDisplayMode stringFormat, int bitCount)
	{
		return 0u;
	}

	private static bool TryParseDisplayStringToUInt(string displayString, DataDisplayMode stringFormat, int bitCount, out uint raw)
	{
		raw = default;
		return false;
	}

	private static void SaveChangesToROM()
	{
	}

	private static void DrawScrollEntry(Vector2 topLeft, float width, int index, bool isLayoutPass)
	{
	}

	public static void OnMenuOpened()
	{
	}

	public static void Reset()
	{
	}
}
