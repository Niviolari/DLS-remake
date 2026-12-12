using System;
using System.Collections.Generic;
using DLS.Description;
using DLS.Game;

namespace DLS.Simulation.Matrix
{
	// Matrix / data-oriented simulation engine.
	// The hot loop never walks SimChip or SimPin objects; it only uses flat arrays and a precomputed schedule.
	public sealed class MatrixSimulationEngine
	{
		SimGraph graph;
		readonly Dictionary<PinAddress, int> addressToPin = new();
		bool dirty = true;

		public bool IsDirty => dirty;
		public bool HasFeedback => graph != null && graph.HasFeedback;
		public bool HasGraph => graph != null;
		public int NodeCount => graph?.NodeCount ?? 0;
		public int PinCount => graph?.PinCount ?? 0;
		public int ScheduleLength => graph?.Ops.Length ?? 0;

		public void MarkDirty() => dirty = true;

		public void Reset()
		{
			graph = null;
			dirty = true;
			addressToPin.Clear();
		}

		public void Compile(SimChip root)
		{
			if (root == null)
			{
				graph = null;
				dirty = false;
				addressToPin.Clear();
				return;
			}

			graph = SimGraphCompiler.Build(root, Simulator.rng);
			BuildAddressMap();
			dirty = false;
		}

		void BuildAddressMap()
		{
			addressToPin.Clear();

			for (int node = 0; node < graph.NodeCount; node++)
			{
				bool isRoot = node == graph.RootNodeIndex;

				int inputStart = graph.NodeInputPinStart[node];
				int inputEnd = inputStart + graph.NodeInputPinCount[node];
				for (int i = inputStart; i < inputEnd; i++)
				{
					AddAddress(node, graph.NodeInputPins[i], isRoot);
				}

				int outputStart = graph.NodeOutputPinStart[node];
				int outputEnd = outputStart + graph.NodeOutputPinCount[node];
				for (int i = outputStart; i < outputEnd; i++)
				{
					AddAddress(node, graph.NodeOutputPins[i], isRoot);
				}
			}
		}

		void AddAddress(int node, int pin, bool isRoot)
		{
			int pinId = graph.Pins[pin].ID;
			PinAddress address = isRoot ? new PinAddress(pinId, 0) : new PinAddress(graph.NodeIds[node], pinId);
			addressToPin[address] = pin;
		}

		public bool TryGetPinIndex(PinAddress address, out int pinIndex) => addressToPin.TryGetValue(address, out pinIndex);

		// Copies player-controlled input states into the flat graph. Returns true if any input changed.
		public bool SeedInputs(DevPinInstance[] inputPins)
		{
			if (graph == null || inputPins == null)
			{
				return false;
			}

			bool changed = false;
			for (int i = 0; i < inputPins.Length; i++)
			{
				DevPinInstance input = inputPins[i];
				if (input?.Pin == null)
				{
					continue;
				}

				if (!addressToPin.TryGetValue(input.Pin.Address, out int pin))
				{
					// Can temporarily be out of sync while the main thread edits the graph.
					continue;
				}

				uint state = input.Pin.PlayerInputState;
				if (graph.PinStates[pin] != state)
				{
					graph.PinStates[pin] = state;
					changed = true;
				}
			}

			return changed;
		}

		public void Evaluate(int frame, int stepsPerClockTransition, SimAudio audio, bool inputsChanged)
		{
			if (graph == null)
			{
				return;
			}

			bool force = graph.ForceAll;

			// Whole-circuit idle fast path: if nothing can change spontaneously and no
			// external input changed, the one-pass schedule would produce exactly the
			// same state again.
			if (!force && !inputsChanged && !graph.HasAutonomousChips)
			{
				return;
			}

			SimOp[] ops = graph.Ops;
			for (int i = 0; i < ops.Length; i++)
			{
				SimOp op = ops[i];
				switch (op.Type)
				{
					case SimOpType.ProcessBuiltin:
						if (force || ShouldProcessNode(op.NodeIndex))
						{
							SimKernels.Process(graph, op.NodeIndex, frame, stepsPerClockTransition, audio);
							SnapshotNodeInputs(op.NodeIndex);
						}
						break;

					case SimOpType.PropagateNodeInputs:
						PropagateNodePins(op.NodeIndex, true, frame, force);
						break;

					case SimOpType.PropagateNodeOutputs:
						PropagateNodePins(op.NodeIndex, false, frame, force);
						break;
				}
			}

			graph.ForceAll = false;
		}

		bool ShouldProcessNode(int node)
		{
			// Time-dependent / externally edited chips must always run.
			if (SimKernels.MustProcessEveryFrame(graph.NodeTypes[node]))
			{
				return true;
			}

			int start = graph.NodeInputPinStart[node];
			int count = graph.NodeInputPinCount[node];
			for (int i = 0; i < count; i++)
			{
				int pin = graph.NodeInputPins[start + i];
				if (graph.PinStates[pin] != graph.NodeInputSnapshot[start + i])
				{
					return true;
				}
			}

			return false;
		}

		void SnapshotNodeInputs(int node)
		{
			int start = graph.NodeInputPinStart[node];
			int count = graph.NodeInputPinCount[node];
			for (int i = 0; i < count; i++)
			{
				graph.NodeInputSnapshot[start + i] = graph.PinStates[graph.NodeInputPins[start + i]];
			}
		}

		void PropagateNodePins(int node, bool inputs, int frame, bool force)
		{
			int pinStart = inputs ? graph.NodeInputPinStart[node] : graph.NodeOutputPinStart[node];
			int pinCount = inputs ? graph.NodeInputPinCount[node] : graph.NodeOutputPinCount[node];
			int[] pinList = inputs ? graph.NodeInputPins : graph.NodeOutputPins;

			for (int i = 0; i < pinCount; i++)
			{
				int pin = pinList[pinStart + i];
				uint state = graph.PinStates[pin];

				// If the value is unchanged and no target needs a full conflict merge,
				// no wire has to be touched. This is the dirty-evaluation fast path.
				if (!force && state == graph.PinLastPropagatedState[pin] && !graph.PinHasMultiSourceTarget[pin])
				{
					continue;
				}

				graph.PinLastPropagatedState[pin] = state;

				int edgeStart = graph.PinOutEdgeStart[pin];
				int edgeEnd = graph.PinOutEdgeStart[pin + 1];
				for (int e = edgeStart; e < edgeEnd; e++)
				{
					ReceiveInput(pin, graph.PinOutEdgeTargets[e], state, frame);
				}
			}
		}

		// Exact port of SimPin.ReceiveInput's merge rules.
		void ReceiveInput(int sourcePin, int targetPin, uint sourceState, int frame)
		{
			int received;
			if (graph.PinLastReceivedFrame[targetPin] != frame)
			{
				graph.PinLastReceivedFrame[targetPin] = frame;
				received = 0;
			}
			else
			{
				received = graph.PinReceivedCount[targetPin];
			}

			uint targetState = graph.PinStates[targetPin];
			bool set;

			if (received > 0)
			{
				// Conflicting inputs: choose at random whether to accept or reject the new source.
				// For multi-bit pins this choice is identical for all bits, exactly as before.
				uint or = sourceState | targetState;
				uint and = sourceState & targetState;
				ushort bitsNew = (ushort)(Simulator.RandomBool() ? or : and);

				ushort mask = (ushort)(or >> 16);
				bitsNew = (ushort)((bitsNew & ~mask) | ((ushort)or & mask));

				ushort tristateNew = (ushort)(and >> 16);
				uint stateNew = (uint)(bitsNew | (tristateNew << 16));
				set = stateNew != targetState;
				graph.PinStates[targetPin] = stateNew;
			}
			else
			{
				// First source this frame: accept it unconditionally.
				graph.PinStates[targetPin] = sourceState;
				set = true;
			}

			if (set)
			{
				graph.PinLatestSource[targetPin] = sourcePin;
			}

			graph.PinReceivedCount[targetPin] = received + 1;
		}

		// Copy authoritative flat states back into the object mirrors used by rendering and UI.
		public void SyncMirrors()
		{
			if (graph == null)
			{
				return;
			}

			for (int i = 0; i < graph.PinCount; i++)
			{
				SimPin pin = graph.Pins[i];
				pin.State = graph.PinStates[i];

				int source = graph.PinLatestSource[i];
				if (source >= 0)
				{
					pin.latestSourceID = graph.Pins[source].ID;
					pin.latestSourceParentChipID = graph.NodeIds[graph.PinOwnerNode[source]];
				}
				else
				{
					pin.latestSourceID = -1;
					pin.latestSourceParentChipID = -1;
				}
			}
		}
	}
}
