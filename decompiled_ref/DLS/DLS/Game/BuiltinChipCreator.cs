using DLS.Description;
using UnityEngine;

namespace DLS.Game;

public static class BuiltinChipCreator
{
	private static readonly Color ChipCol_SplitMerge;

	public static ChipDescription[] CreateAllBuiltinChipDescriptions()
	{
		return null;
	}

	private static ChipDescription CreateNand()
	{
		return null;
	}

	private static ChipDescription CreateBuzzer()
	{
		return null;
	}

	private static ChipDescription dev_CreateRAM_8()
	{
		return null;
	}

	private static ChipDescription CreateROM_8()
	{
		return null;
	}

	private static ChipDescription CreateInputKeyChip()
	{
		return null;
	}

	private static ChipDescription CreateTristateBuffer()
	{
		return null;
	}

	private static ChipDescription CreateClock()
	{
		return null;
	}

	private static ChipDescription CreatePulse()
	{
		return null;
	}

	private static ChipDescription CreateBitConversionChip(ChipType chipType, PinBitCount bitCountIn, PinBitCount bitCountOut, int numIn, int numOut)
	{
		return null;
	}

	private static string GetPinName(int pinIndex, int pinCount, bool isInput)
	{
		return null;
	}

	private static ChipDescription CreateDisplay7Seg()
	{
		return null;
	}

	private static ChipDescription CreateDisplayRGB()
	{
		return null;
	}

	private static ChipDescription CreateDisplayDot()
	{
		return null;
	}

	public static ChipDescription CreateInputOrOutputPin(ChipType type)
	{
		return null;
	}

	private static Vector2 BusChipSize(PinBitCount bitCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static ChipDescription CreateBus(PinBitCount bitCount)
	{
		return null;
	}

	private static ChipDescription CreateDisplayLED()
	{
		return null;
	}

	private static ChipDescription CreateBusTerminus(PinBitCount bitCount)
	{
		return null;
	}

	private static ChipDescription CreateBuiltinChipDescription(ChipType type, Vector2 size, Color col, PinDescription[] inputs, PinDescription[] outputs, DisplayDescription[] displays = null, NameDisplayLocation nameLoc = NameDisplayLocation.Centre)
	{
		return null;
	}

	private static PinDescription CreatePinDescription(string name, int id, PinBitCount bitCount = PinBitCount.Bit1)
	{
		return default;
	}

	private static float CalculateGridSnappedWidth(float desiredWidth)
	{
		return 0f;
	}

	private static void ValidatePinIDs(PinDescription[] inputs, PinDescription[] outputs, string chipName)
	{
	}
}
