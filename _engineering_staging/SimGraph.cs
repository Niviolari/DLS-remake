using DLS.Description;

namespace DLS.Simulation.Matrix
{
	internal enum SimOpType : byte
	{
		PropagateNodeInputs,
		ProcessBuiltin,
		PropagateNodeOutputs
	}

	internal readonly struct SimOp
	{
		public readonly SimOpType Type;
		public readonly int NodeIndex;

		public SimOp(SimOpType type, int nodeIndex)
		{
			Type = type;
			NodeIndex = nodeIndex;
		}
	}

	// Flat, data-oriented representation of a sim chip tree.
	// The object graph (SimChip/SimPin) is only used to build this representation and to draw the UI.
	internal sealed class SimGraph
	{
		public SimChip Root;
		public int RootNodeIndex;

		// ---- Nodes (one per SimChip, including custom container chips and the root) ----
		public int NodeCount;
		public SimChip[] Nodes;
		public ChipType[] NodeTypes;
		public bool[] NodeIsBuiltin;
		public uint[][] NodeInternalStates;
		public int[] NodeIds;

		// Input/output pins of each node, as indices into the global pin arrays.
		public int[] NodeInputPinStart;
		public int[] NodeInputPinCount;
		public int[] NodeOutputPinStart;
		public int[] NodeOutputPinCount;
		public int[] NodeInputPins;
		public int[] NodeOutputPins;

		// Snapshot of input pin states from the last time the node's kernel was executed.
		// Indexed with the same offset as NodeInputPins.
		public uint[] NodeInputSnapshot;

		// Order in which child chips are visited (only used for custom containers).
		public int[][] NodeChildOrder;

		// ---- Pins ----
		public int PinCount;
		public SimPin[] Pins;
		public uint[] PinStates;
		public int[] PinOwnerNode;

		// CSR adjacency: outgoing wire edges for every pin.
		public int[] PinOutEdgeStart;
		public int[] PinOutEdgeTargets;

		// Conflict resolution / per-frame bookkeeping.
		public int[] PinLastReceivedFrame;
		public int[] PinReceivedCount;
		public int[] PinLatestSource;

		// Dirty-evaluation bookkeeping.
		public uint[] PinLastPropagatedState;
		public bool[] PinHasMultiSourceTarget;

		// ---- Schedule and flags ----
		public SimOp[] Ops;
		public bool HasAutonomousChips;
		public bool HasFeedback;
		public bool ForceAll;
	}
}
