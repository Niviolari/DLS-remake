using System.Collections.Generic;
using System.Linq;
using DLS.Description;
using DLS.Game;
using UnityEngine;

namespace DLS.SaveSystem;

public static class DescriptionCreator
{
	public static ChipDescription CreateChipDescription(DevChipInstance chip)
	{
		return null;
	}

	private static IOrderedEnumerable<DevPinInstance> OrderPins(IEnumerable<DevPinInstance> pins)
	{
		return null;
	}

	public static SubChipDescription CreateSubChipDescription(SubChipInstance subChip)
	{
		return default;
	}

	public static SubChipDescription CreateBuiltinSubChipDescriptionForPlacement(ChipType type, string name, int id, Vector2 position)
	{
		return default;
	}

	public static uint[] CreateDefaultInstanceData(ChipType type)
	{
		return null;
	}

	public static void UpdateWireIndicesForDescriptionCreation(DevChipInstance chip)
	{
	}

	public static WireDescription CreateWireDescription(WireInstance wire)
	{
		return default;
	}

	public static PinDescription CreatePinDescription(DevPinInstance devPin)
	{
		return default;
	}

	private static Color RandomInitialChipColour()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
