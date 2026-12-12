using System;
using DLS.Game;
using Seb.Vis.UI;

namespace DLS.Graphics;

public static class PulseEditMenu
{
	private static SubChipInstance pulseChip;

	private static uint pulseWidth;

	private static readonly UIHandle ID_PulseWidthInput;

	private static readonly Func<string, bool> integerInputValidator;

	public static void DrawMenu()
	{
	}

	public static void OnMenuOpened()
	{
	}

	public static bool ValidatePulseWidthInput(string s)
	{
		return false;
	}
}
