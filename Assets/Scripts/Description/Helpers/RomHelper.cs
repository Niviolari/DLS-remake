using System;
using UnityEngine;

namespace DLS.Description
{
	public readonly struct RomConfig
	{
		public readonly int Rows;
		public readonly int DataBits;
		public readonly int OutputCount;

		public RomConfig(int rows, int dataBits, int outputCount)
		{
			Rows = Mathf.Clamp(rows, RomHelper.MinRows, RomHelper.MaxRows);
			DataBits = dataBits is 4 or 8 or 16 or 32 ? dataBits : 8;
			OutputCount = Mathf.Clamp(outputCount, 1, RomHelper.MaxOutputs);
		}

		public int AddressBits => RomHelper.AddressBitsForRows(Rows);
		public PinBitCount AddressPinBits => ChipTypeHelper.GetPinBitCount(AddressBits);
		public PinBitCount DataPinBits => ChipTypeHelper.GetPinBitCount(DataBits);
	}

	// Layout of the configurable ROM's internal data:
	// [0] magic, [1] rows, [2] data bits, [3] output count,
	// followed by Rows * OutputCount words of data. Each word stores one output port.
	public static class RomHelper
	{
		public const int HeaderSize = 4;
		public const int MinRows = 16;
		public const int MaxRows = 4096;
		public const int MaxOutputs = 4;
		const uint Magic = 0x524F4D31; // "ROM1"

		public static readonly RomConfig DefaultConfig = new(256, 8, 1);

		public static int AddressBitsForRows(int rows)
		{
			int bits = 1;
			while ((1 << bits) < rows && bits < 32) bits++;
			return bits;
		}

		public static bool IsConfigurableRom(uint[] data) => data != null && data.Length >= HeaderSize && data[0] == Magic;

		public static RomConfig ReadConfig(uint[] data)
		{
			if (!IsConfigurableRom(data)) return DefaultConfig;

			return new RomConfig(
				(int)Math.Min(data[1], (uint)MaxRows),
				(int)data[2],
				(int)Math.Min(data[3], (uint)MaxOutputs));
		}

		public static uint[] CreateDefaultData() => CreateData(DefaultConfig);

		public static uint[] CreateData(RomConfig config)
		{
			uint[] result = new uint[HeaderSize + config.Rows * config.OutputCount];
			result[0] = Magic;
			result[1] = (uint)config.Rows;
			result[2] = (uint)config.DataBits;
			result[3] = (uint)config.OutputCount;
			return result;
		}

		public static PinDescription[] CreateInputPins(RomConfig config)
		{
			return new[]
			{
				CreatePin("ADDRESS", 0, config.AddressPinBits, PinValueDisplayMode.UnsignedDecimal)
			};
		}

		public static PinDescription[] CreateOutputPins(RomConfig config)
		{
			PinDescription[] pins = new PinDescription[config.OutputCount];
			for (int i = 0; i < pins.Length; i++)
			{
				pins[i] = CreatePin("OUT " + (i + 1), i + 1, config.DataPinBits, PinValueDisplayMode.UnsignedDecimal);
			}

			return pins;
		}

		static PinDescription CreatePin(string name, int id, PinBitCount bitCount, PinValueDisplayMode displayMode)
		{
			return new PinDescription(name, id, Vector2.zero, bitCount, PinColour.Red, displayMode);
		}
	}
}
