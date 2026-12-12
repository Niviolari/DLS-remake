namespace DLS.Simulation;

public static class PinState
{
	public static ushort GetBitStates(uint state)
	{
		return 0;
	}

	public static ushort GetTristateFlags(uint state)
	{
		return 0;
	}

	public static void Set(ref uint state, ushort bitStates, ushort tristateFlags)
	{
	}

	public static void Set(ref uint state, uint other)
	{
	}

	public static ushort GetBitTristatedValue(uint state, int bitIndex)
	{
		return 0;
	}

	public static bool FirstBitHigh(uint state)
	{
		return false;
	}

	public static void Set4BitFrom8BitSource(ref uint state, uint source8bit, bool firstNibble)
	{
	}

	public static void Set8BitFrom4BitSources(ref uint state, uint a, uint b)
	{
	}

	public static void Toggle(ref uint state, int bitIndex)
	{
	}

	public static void SetAllDisconnected(ref uint state)
	{
	}
}
