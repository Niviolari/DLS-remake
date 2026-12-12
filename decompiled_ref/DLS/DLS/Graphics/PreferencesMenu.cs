using System;
using DLS.Description;
using DLS.Game;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class PreferencesMenu
{
	private static readonly string[] PinDisplayOptions;

	private static readonly string[] GridDisplayOptions;

	private static readonly string[] SnappingOptions;

	private static readonly string[] StraightWireOptions;

	private static readonly string[] SimulationStatusOptions;

	private static readonly Vector2 entrySize;

	public static readonly Vector2 settingFieldSize;

	private static readonly UIHandle ID_MainPinNames;

	private static readonly UIHandle ID_ChipPinNames;

	private static readonly UIHandle ID_GridDisplay;

	private static readonly UIHandle ID_Snapping;

	private static readonly UIHandle ID_StraightWires;

	private static readonly UIHandle ID_SimStatus;

	private static readonly UIHandle ID_SimFrequencyField;

	private static readonly UIHandle ID_ClockSpeedInput;

	private static readonly string showGridLabel;

	private static readonly string simStatusLabel;

	private static readonly Func<string, bool> integerInputValidator;

	private static double simAvgTicksPerSec_delayedRefreshForUI;

	private static float lastSimAvgTicksPerSecRefreshTime;

	private static float lastSimTickRateSetTime;

	private static ProjectDescription originalProjectDesc;

	private static string currentSimSpeedString;

	private static Color currentSimSpeedStringColour;

	public static void DrawMenu(Project project)
	{
	}

	public static void OnMenuOpened()
	{
	}

	private static void UpdateUIFromDescription()
	{
	}

	public static void HandleKeyboardShortcuts()
	{
	}

	private static void UpdateSimSpeedString(Project project)
	{
	}

	public static bool ValidateIntegerInput(string s)
	{
		return false;
	}

	public static Color GetSimFrequencyErrorCol()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static string CreateShortcutString(string s)
	{
		return null;
	}
}
