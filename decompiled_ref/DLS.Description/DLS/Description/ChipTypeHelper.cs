using System.Collections.Generic;

namespace DLS.Description;

public static class ChipTypeHelper
{
	private static readonly Dictionary<ChipType, string> Names;

	public static string GetName(ChipType type)
	{
		return null;
	}

	public static bool IsBusType(ChipType type)
	{
		return false;
	}

	public static bool IsBusOriginType(ChipType type)
	{
		return false;
	}

	public static bool IsBusTerminusType(ChipType type)
	{
		return false;
	}

	public static bool IsRomType(ChipType type)
	{
		return false;
	}

	public static ChipType GetCorrespondingBusTerminusType(ChipType type)
	{
		return ChipType.Custom;
	}

	public static ChipType GetPinType(bool isInput, PinBitCount numBits)
	{
		return ChipType.Custom;
	}

	public static (bool, bool, PinBitCount) IsInputOrOutputPin(ChipType type)
	{
		return default;
	}
}
