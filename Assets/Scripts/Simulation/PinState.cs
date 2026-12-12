namespace DLS.Simulation
{
	// Helper class for dealing with pin state.
	// Pin state is stored as a uint64, with format:
	// Tristate flags (most significant 32 bits) | Bit states (least significant 32 bits)
	// This supports buses from 1 to 32 bits wide while keeping the exact same
	// tri-state behaviour as the old 16-bit (practically 8-bit) representation.
	public static class PinState
	{
		public const int MaxBitCount = 32;

		// Each bit has three possible states (tri-state logic):
		public const uint LogicLow = 0;
		public const uint LogicHigh = 1;
		public const uint LogicDisconnected = 2;

		// Mask for a single bit (bit state and its tristate flag)
		public const ulong SingleBitMask = 1UL | (1UL << MaxBitCount);
		public static uint GetBitStates(ulong state) => (uint)state;
		public static uint GetTristateFlags(ulong state) => (uint)(state >> MaxBitCount);

		public static void Set(ref ulong state, uint bitStates, uint tristateFlags)
		{
			state = bitStates | ((ulong)tristateFlags << MaxBitCount);
		}

		public static void Set(ref ulong state, ulong other) => state = other;

		public static uint GetBitTristatedValue(ulong state, int bitIndex)
		{
			uint bitState = (GetBitStates(state) >> bitIndex) & 1;
			uint tri = (GetTristateFlags(state) >> bitIndex) & 1;
			return bitState | (tri << 1); // Combine to form tri-stated value: 0 = LOW, 1 = HIGH, 2 = DISCONNECTED
		}

		public static bool FirstBitHigh(ulong state) => (state & 1) == LogicHigh;

		public static void Toggle(ref ulong state, int bitIndex)
		{
			uint bitStates = GetBitStates(state);
			bitStates ^= 1u << bitIndex;

			// Clear tristate flags (can't be disconnected if toggling as only input dev pins are allowed)
			Set(ref state, bitStates, 0);
		}

		public static void SetAllDisconnected(ref ulong state) => Set(ref state, 0, uint.MaxValue);

		// ---- Bus helpers (used by split/merge chips and by configurable builtin chips) ----

		// Value mask with the lowest 'bitCount' bits set.
		public static ulong ValueMask(int bitCount)
		{
			if (bitCount <= 0) return 0;
			if (bitCount >= MaxBitCount) return uint.MaxValue;
			return (1UL << bitCount) - 1;
		}

		// Extracts a group of bits (including their tristate flags) from a state.
		// The result has the group at bit positions [0..bitCount) and its tristate
		// flags at [32..32+bitCount).
		public static ulong ExtractBits(ulong state, int startBit, int bitCount)
		{
			ulong valueMask = ValueMask(bitCount);
			ulong value = (state >> startBit) & valueMask;
			ulong tristate = (state >> (MaxBitCount + startBit)) & valueMask;
			return value | (tristate << MaxBitCount);
		}

		// Inserts a group of bits (including tristate flags) into a state.
		public static ulong InsertBits(ulong target, ulong group, int startBit, int bitCount)
		{
			ulong valueMask = ValueMask(bitCount);
			ulong mask = (valueMask | (valueMask << MaxBitCount)) << startBit;
			return (target & ~mask) | ((group & (valueMask | (valueMask << MaxBitCount))) << startBit);
		}
	}
}
