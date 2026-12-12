using System;
using System.Collections.Generic;

namespace DLS.Description
{
	public static class ChipTypeHelper
	{
		const string mulSymbol = "\u00d7";

		static readonly Dictionary<ChipType, string> Names = new()
		{
			// ---- Basic Chips ----
			{ ChipType.Nand, "NAND" },
			{ ChipType.Clock, "CLOCK" },
			{ ChipType.Pulse, "PULSE" },
			{ ChipType.TriStateBuffer, "3-STATE BUFFER" },
			// ---- Memory ----
			{ ChipType.dev_Ram_8Bit, "dev.RAM-8" },
			{ ChipType.Rom_256x16, $"ROM 256{mulSymbol}16" },
			{ ChipType.Rom_Configurable, "ROM" },
			// ---- Split / Merge ----
			{ ChipType.Split_4To1Bit, "4-1BIT" },
			{ ChipType.Split_8To1Bit, "8-1BIT" },
			{ ChipType.Split_8To4Bit, "8-4BIT" },
			{ ChipType.Merge_4To8Bit, "4-8BIT" },
			{ ChipType.Merge_1To8Bit, "1-8BIT" },
			{ ChipType.Merge_1To4Bit, "1-4BIT" },
			{ ChipType.Split_16To1Bit, "16-1BIT" },
			{ ChipType.Split_16To8Bit, "16-8BIT" },
			{ ChipType.Split_16To4Bit, "16-4BIT" },
			{ ChipType.Merge_1To16Bit, "1-16BIT" },
			{ ChipType.Merge_8To16Bit, "8-16BIT" },
			{ ChipType.Merge_4To16Bit, "4-16BIT" },
			{ ChipType.Split_32To1Bit, "32-1BIT" },
			{ ChipType.Split_32To16Bit, "32-16BIT" },
			{ ChipType.Split_32To8Bit, "32-8BIT" },
			{ ChipType.Split_32To4Bit, "32-4BIT" },
			{ ChipType.Merge_1To32Bit, "1-32BIT" },
			{ ChipType.Merge_16To32Bit, "16-32BIT" },
			{ ChipType.Merge_8To32Bit, "8-32BIT" },
			{ ChipType.Merge_4To32Bit, "4-32BIT" },
			// ---- Displays -----
			{ ChipType.DisplayRGB, "RGB DISPLAY" },
			{ ChipType.DisplayDot, "DOT DISPLAY" },
			{ ChipType.DisplayXY_Mono, "XY DISPLAY" },
			{ ChipType.DisplayXY_RGB, "XY DISPLAY RGB" },
			{ ChipType.SevenSegmentDisplay, "7-SEGMENT" },
			{ ChipType.DisplayLED, "LED" },

			{ ChipType.Buzzer, "BUZZER" },

			// ---- Not really chips (but convenient to treat them as such anyway) ----

			// ---- Inputs/Outputs ----
			{ ChipType.In_1Bit, "IN-1" },
			{ ChipType.In_4Bit, "IN-4" },
			{ ChipType.In_8Bit, "IN-8" },
			{ ChipType.In_16Bit, "IN-16" },
			{ ChipType.In_32Bit, "IN-32" },
			{ ChipType.Out_1Bit, "OUT-1" },
			{ ChipType.Out_4Bit, "OUT-4" },
			{ ChipType.Out_8Bit, "OUT-8" },
			{ ChipType.Out_16Bit, "OUT-16" },
			{ ChipType.Out_32Bit, "OUT-32" },
			{ ChipType.Key, "KEY" },
			// ---- Buses ----
			{ ChipType.Bus_1Bit, "BUS-1" },
			{ ChipType.Bus_4Bit, "BUS-4" },
			{ ChipType.Bus_8Bit, "BUS-8" },
			{ ChipType.Bus_16Bit, "BUS-16" },
			{ ChipType.Bus_32Bit, "BUS-32" },
			{ ChipType.BusTerminus_1Bit, "BUS-TERMINUS-1" },
			{ ChipType.BusTerminus_4Bit, "BUS-TERMINUS-4" },
			{ ChipType.BusTerminus_8Bit, "BUS-TERMINUS-8" },
			{ ChipType.BusTerminus_16Bit, "BUS-TERMINUS-16" },
			{ ChipType.BusTerminus_32Bit, "BUS-TERMINUS-32" }
		};

		public static string GetName(ChipType type) => Names[type];

		public static bool IsBusType(ChipType type) => IsBusOriginType(type) || IsBusTerminusType(type);

		public static bool IsBusOriginType(ChipType type) => type is ChipType.Bus_1Bit or ChipType.Bus_4Bit or ChipType.Bus_8Bit or ChipType.Bus_16Bit or ChipType.Bus_32Bit;

		public static bool IsBusTerminusType(ChipType type) => type is ChipType.BusTerminus_1Bit or ChipType.BusTerminus_4Bit or ChipType.BusTerminus_8Bit or ChipType.BusTerminus_16Bit or ChipType.BusTerminus_32Bit;

		public static bool IsRomType(ChipType type) => type is ChipType.Rom_256x16 or ChipType.Rom_Configurable;

		public static bool IsXYDisplayType(ChipType type) => type is ChipType.DisplayXY_Mono or ChipType.DisplayXY_RGB;

		public static ChipType GetCorrespondingBusTerminusType(ChipType type)
		{
			return type switch
			{
				ChipType.Bus_1Bit => ChipType.BusTerminus_1Bit,
				ChipType.Bus_4Bit => ChipType.BusTerminus_4Bit,
				ChipType.Bus_8Bit => ChipType.BusTerminus_8Bit,
				ChipType.Bus_16Bit => ChipType.BusTerminus_16Bit,
				ChipType.Bus_32Bit => ChipType.BusTerminus_32Bit,
				_ => throw new Exception("No corresponding bus terminus found for type: " + type)
			};
		}

		public static ChipType GetPinType(bool isInput, PinBitCount numBits)
		{
			if (isInput)
			{
				return numBits switch
				{
					PinBitCount.Bit1 => ChipType.In_1Bit,
					PinBitCount.Bit4 => ChipType.In_4Bit,
					PinBitCount.Bit8 => ChipType.In_8Bit,
					PinBitCount.Bit16 => ChipType.In_16Bit,
					PinBitCount.Bit32 => ChipType.In_32Bit,
					_ => throw new Exception("No input pin type found for bitcount: " + numBits)
				};
			}

			return numBits switch
			{
				PinBitCount.Bit1 => ChipType.Out_1Bit,
				PinBitCount.Bit4 => ChipType.Out_4Bit,
				PinBitCount.Bit8 => ChipType.Out_8Bit,
				PinBitCount.Bit16 => ChipType.Out_16Bit,
				PinBitCount.Bit32 => ChipType.Out_32Bit,
				_ => throw new Exception("No output pin type found for bitcount: " + numBits)
			};
		}

		public static (bool isInput, bool isOutput, PinBitCount numBits) IsInputOrOutputPin(ChipType type)
		{
			return type switch
			{
				ChipType.In_1Bit => (true, false, PinBitCount.Bit1),
				ChipType.Out_1Bit => (false, true, PinBitCount.Bit1),
				ChipType.In_4Bit => (true, false, PinBitCount.Bit4),
				ChipType.Out_4Bit => (false, true, PinBitCount.Bit4),
				ChipType.In_8Bit => (true, false, PinBitCount.Bit8),
				ChipType.Out_8Bit => (false, true, PinBitCount.Bit8),
				ChipType.In_16Bit => (true, false, PinBitCount.Bit16),
				ChipType.Out_16Bit => (false, true, PinBitCount.Bit16),
				ChipType.In_32Bit => (true, false, PinBitCount.Bit32),
				ChipType.Out_32Bit => (false, true, PinBitCount.Bit32),
				_ => (false, false, PinBitCount.Bit1)
			};
		}

		// Returns true if the type is one of the split or merge chips.
		// groupBits: width of each resulting / incoming bus
		// groupCount: number of resulting / incoming buses
		public static bool TryGetSplitMergeInfo(ChipType type, out int groupBits, out int groupCount, out bool isSplit)
		{
			switch (type)
			{
				case ChipType.Split_4To1Bit: groupBits = 1; groupCount = 4; isSplit = true; return true;
				case ChipType.Split_8To4Bit: groupBits = 4; groupCount = 2; isSplit = true; return true;
				case ChipType.Split_8To1Bit: groupBits = 1; groupCount = 8; isSplit = true; return true;
				case ChipType.Merge_1To4Bit: groupBits = 1; groupCount = 4; isSplit = false; return true;
				case ChipType.Merge_1To8Bit: groupBits = 1; groupCount = 8; isSplit = false; return true;
				case ChipType.Merge_4To8Bit: groupBits = 4; groupCount = 2; isSplit = false; return true;

				case ChipType.Split_16To1Bit: groupBits = 1; groupCount = 16; isSplit = true; return true;
				case ChipType.Split_16To8Bit: groupBits = 8; groupCount = 2; isSplit = true; return true;
				case ChipType.Split_16To4Bit: groupBits = 4; groupCount = 4; isSplit = true; return true;
				case ChipType.Merge_1To16Bit: groupBits = 1; groupCount = 16; isSplit = false; return true;
				case ChipType.Merge_8To16Bit: groupBits = 8; groupCount = 2; isSplit = false; return true;
				case ChipType.Merge_4To16Bit: groupBits = 4; groupCount = 4; isSplit = false; return true;

				case ChipType.Split_32To1Bit: groupBits = 1; groupCount = 32; isSplit = true; return true;
				case ChipType.Split_32To16Bit: groupBits = 16; groupCount = 2; isSplit = true; return true;
				case ChipType.Split_32To8Bit: groupBits = 8; groupCount = 4; isSplit = true; return true;
				case ChipType.Split_32To4Bit: groupBits = 4; groupCount = 8; isSplit = true; return true;
				case ChipType.Merge_1To32Bit: groupBits = 1; groupCount = 32; isSplit = false; return true;
				case ChipType.Merge_16To32Bit: groupBits = 16; groupCount = 2; isSplit = false; return true;
				case ChipType.Merge_8To32Bit: groupBits = 8; groupCount = 4; isSplit = false; return true;
				case ChipType.Merge_4To32Bit: groupBits = 4; groupCount = 8; isSplit = false; return true;

				default: groupBits = 0; groupCount = 0; isSplit = false; return false;
			}
		}

		public static PinBitCount GetPinBitCount(int bitCount)
		{
			return bitCount switch
			{
				<= 1 => PinBitCount.Bit1,
				<= 4 => PinBitCount.Bit4,
				<= 8 => PinBitCount.Bit8,
				<= 16 => PinBitCount.Bit16,
				_ => PinBitCount.Bit32
			};
		}
	}
}
