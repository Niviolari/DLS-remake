using System;
using System.Collections.Generic;
using DLS.Description;

namespace DLS.Simulation.Matrix
{
	// Converts the object-based SimChip graph into flat arrays + a linear execution plan.
	// This runs only when the graph changes, never per simulation step.
	internal static class SimGraphCompiler
	{
		public static SimGraph Build(SimChip root, Random rng)
		{
			SimGraph graph = new()
			{
				Root = root,
				RootNodeIndex = 0
			};

			List<SimChip> nodes = new();
			List<int> nodeInputStart = new();
			List<int> nodeInputCount = new();
			List<int> nodeOutputStart = new();
			List<int> nodeOutputCount = new();
			List<int> inputPins = new();
			List<int> outputPins = new();
			List<SimPin> pins = new();

			Dictionary<SimChip, int> nodeIndex = new();
			Dictionary<SimPin, int> pinIndex = new();

			Collect(root, nodes, nodeIndex, pins, pinIndex, inputPins, outputPins, nodeInputStart, nodeInputCount, nodeOutputStart, nodeOutputCount);

			graph.NodeCount = nodes.Count;
			graph.Nodes = nodes.ToArray();
			graph.NodeTypes = new ChipType[graph.NodeCount];
			graph.NodeIsBuiltin = new bool[graph.NodeCount];
			graph.NodeInternalStates = new uint[graph.NodeCount][];
			graph.NodeIds = new int[graph.NodeCount];
			graph.NodeInputPinStart = nodeInputStart.ToArray();
			graph.NodeInputPinCount = nodeInputCount.ToArray();
			graph.NodeOutputPinStart = nodeOutputStart.ToArray();
			graph.NodeOutputPinCount = nodeOutputCount.ToArray();
			graph.NodeInputPins = inputPins.ToArray();
			graph.NodeOutputPins = outputPins.ToArray();
			graph.NodeChildOrder = new int[graph.NodeCount][];
			graph.NodeInputSnapshot = new uint[inputPins.Count];

			graph.HasAutonomousChips = false;

			for (int i = 0; i < graph.NodeCount; i++)
			{
				SimChip chip = graph.Nodes[i];
				graph.NodeTypes[i] = chip.ChipType;
				graph.NodeIsBuiltin[i] = chip.IsBuiltin;
				graph.NodeInternalStates[i] = chip.InternalState;
				graph.NodeIds[i] = chip.ID;
				graph.NodeChildOrder[i] = Array.Empty<int>();

				if (IsAutonomous(chip.ChipType))
				{
					graph.HasAutonomousChips = true;
				}
			}

			graph.PinCount = pins.Count;
			graph.Pins = pins.ToArray();
			graph.PinStates = new uint[graph.PinCount];
			graph.PinOwnerNode = new int[graph.PinCount];
			graph.PinOutEdgeStart = new int[graph.PinCount + 1];
			graph.PinLastReceivedFrame = new int[graph.PinCount];
			graph.PinReceivedCount = new int[graph.PinCount];
			graph.PinLatestSource = new int[graph.PinCount];
			graph.PinHasMultiSourceTarget = new bool[graph.PinCount];

			for (int i = 0; i < graph.PinCount; i++)
			{
				graph.PinStates[i] = graph.Pins[i].State;
				graph.PinLastReceivedFrame[i] = int.MinValue;
				graph.PinLatestSource[i] = -1;
			}

			// Which node owns each pin.
			for (int node = 0; node < graph.NodeCount; node++)
			{
				int inputStart = graph.NodeInputPinStart[node];
				int inputEnd = inputStart + graph.NodeInputPinCount[node];
				for (int i = inputStart; i < inputEnd; i++)
				{
					graph.PinOwnerNode[graph.NodeInputPins[i]] = node;
				}

				int outputStart = graph.NodeOutputPinStart[node];
				int outputEnd = outputStart + graph.NodeOutputPinCount[node];
				for (int i = outputStart; i < outputEnd; i++)
				{
					graph.PinOwnerNode[graph.NodeOutputPins[i]] = node;
				}
			}

			// Count outgoing and incoming edges. Incoming counts are needed for the
			// readiness calculation; outgoing counts are used to build the CSR layout.
			int[] incomingCount = new int[graph.PinCount];
			int[] outgoingCount = new int[graph.PinCount];

			for (int source = 0; source < graph.PinCount; source++)
			{
				SimPin[] targets = graph.Pins[source].ConnectedTargetPins;
				for (int i = 0; i < targets.Length; i++)
				{
					if (targets[i] != null && pinIndex.TryGetValue(targets[i], out int target))
					{
						outgoingCount[source]++;
						incomingCount[target]++;
					}
				}
			}

			int totalEdges = 0;
			for (int i = 0; i < graph.PinCount; i++)
			{
				graph.PinOutEdgeStart[i] = totalEdges;
				totalEdges += outgoingCount[i];
			}
			graph.PinOutEdgeStart[graph.PinCount] = totalEdges;
			graph.PinOutEdgeTargets = new int[totalEdges];

			int[] fill = new int[graph.PinCount];
			for (int source = 0; source < graph.PinCount; source++)
			{
				SimPin[] targets = graph.Pins[source].ConnectedTargetPins;
				for (int i = 0; i < targets.Length; i++)
				{
					if (targets[i] != null && pinIndex.TryGetValue(targets[i], out int target))
					{
						graph.PinOutEdgeTargets[graph.PinOutEdgeStart[source] + fill[source]] = target;
						fill[source]++;

						if (incomingCount[target] > 1)
						{
							graph.PinHasMultiSourceTarget[source] = true;
						}
					}
				}
			}

			// ---- Structural reorder (same readiness rule as the old StepChipReorder) ----
			// No values are propagated here; only "which pins have received their connections".
			int[] received = new int[graph.PinCount];
			bool hasFeedback = false;

			void PropagateStructural(SimPin sourcePin)
			{
				if (!pinIndex.TryGetValue(sourcePin, out int source))
				{
					return;
				}

				int start = graph.PinOutEdgeStart[source];
				int end = graph.PinOutEdgeStart[source + 1];
				for (int e = start; e < end; e++)
				{
					received[graph.PinOutEdgeTargets[e]]++;
				}
			}

			bool IsReady(SimChip chip)
			{
				for (int i = 0; i < chip.InputPins.Length; i++)
				{
					SimPin pin = chip.InputPins[i];
					int idx = pinIndex[pin];
					if (incomingCount[idx] > 0 && received[idx] < incomingCount[idx])
					{
						return false;
					}
				}

				return true;
			}

			void BuildContainer(int node, bool propagateOwnInputs)
			{
				SimChip chip = graph.Nodes[node];

				if (propagateOwnInputs)
				{
					for (int i = 0; i < chip.InputPins.Length; i++)
					{
						PropagateStructural(chip.InputPins[i]);
					}
				}

				int childCount = chip.SubChips.Length;
				List<int> remaining = new(childCount);
				for (int i = 0; i < childCount; i++)
				{
					SimChip child = chip.SubChips[i];
					if (child != null)
					{
						remaining.Add(nodeIndex[child]);
					}
				}

				List<int> order = new(remaining.Count);

				while (remaining.Count > 0)
				{
					int chosen = -1;
					for (int i = 0; i < remaining.Count; i++)
					{
						if (IsReady(graph.Nodes[remaining[i]]))
						{
							chosen = i;
							break;
						}
					}

					if (chosen < 0)
					{
						hasFeedback = true;
						chosen = rng.Next(0, remaining.Count);

						// If processing in random order, save buses for last (as in the old simulator).
						bool nonBusRemaining = false;
						for (int i = 0; i < remaining.Count; i++)
						{
							if (!ChipTypeHelper.IsBusOriginType(graph.NodeTypes[remaining[i]]))
							{
								nonBusRemaining = true;
								break;
							}
						}

						if (nonBusRemaining)
						{
							while (ChipTypeHelper.IsBusOriginType(graph.NodeTypes[remaining[chosen]]))
							{
								chosen = (chosen + 1) % remaining.Count;
							}
						}
					}

					int child = remaining[chosen];
					remaining.RemoveAt(chosen);
					order.Add(child);

					if (!graph.NodeIsBuiltin[child])
					{
						BuildContainer(child, true);
					}

					SimChip childChip = graph.Nodes[child];
					for (int i = 0; i < childChip.OutputPins.Length; i++)
					{
						PropagateStructural(childChip.OutputPins[i]);
					}
				}

				graph.NodeChildOrder[node] = order.ToArray();
			}

			// Root input dev-pins are propagated at the start of each frame.
			for (int i = 0; i < root.InputPins.Length; i++)
			{
				PropagateStructural(root.InputPins[i]);
			}

			BuildContainer(graph.RootNodeIndex, false);
			graph.HasFeedback = hasFeedback;

			// ---- Linear schedule ----
			List<SimOp> ops = new();

			void EmitContainer(int node)
			{
				ops.Add(new SimOp(SimOpType.PropagateNodeInputs, node));

				int[] order = graph.NodeChildOrder[node];
				for (int i = 0; i < order.Length; i++)
				{
					int child = order[i];
					if (graph.NodeIsBuiltin[child])
					{
						ops.Add(new SimOp(SimOpType.ProcessBuiltin, child));
						ops.Add(new SimOp(SimOpType.PropagateNodeOutputs, child));
					}
					else
					{
						EmitContainer(child);
						ops.Add(new SimOp(SimOpType.PropagateNodeOutputs, child));
					}
				}
			}

			EmitContainer(graph.RootNodeIndex);
			graph.Ops = ops.ToArray();
			graph.ForceAll = true;

			return graph;
		}

		static void Collect(
			SimChip chip,
			List<SimChip> nodes,
			Dictionary<SimChip, int> nodeIndex,
			List<SimPin> pins,
			Dictionary<SimPin, int> pinIndex,
			List<int> inputPins,
			List<int> outputPins,
			List<int> nodeInputStart,
			List<int> nodeInputCount,
			List<int> nodeOutputStart,
			List<int> nodeOutputCount)
		{
			int node = nodes.Count;
			nodes.Add(chip);
			nodeIndex[chip] = node;

			nodeInputStart.Add(inputPins.Count);
			nodeInputCount.Add(chip.InputPins.Length);
			for (int i = 0; i < chip.InputPins.Length; i++)
			{
				AddPin(chip.InputPins[i], inputPins, pins, pinIndex);
			}

			nodeOutputStart.Add(outputPins.Count);
			nodeOutputCount.Add(chip.OutputPins.Length);
			for (int i = 0; i < chip.OutputPins.Length; i++)
			{
				AddPin(chip.OutputPins[i], outputPins, pins, pinIndex);
			}

			for (int i = 0; i < chip.SubChips.Length; i++)
			{
				if (chip.SubChips[i] != null)
				{
					Collect(chip.SubChips[i], nodes, nodeIndex, pins, pinIndex, inputPins, outputPins, nodeInputStart, nodeInputCount, nodeOutputStart, nodeOutputCount);
				}
			}
		}

		static void AddPin(SimPin pin, List<int> pinIndices, List<SimPin> pins, Dictionary<SimPin, int> pinIndex)
		{
			pinIndex[pin] = pins.Count;
			pins.Add(pin);
			pinIndices.Add(pins.Count - 1);
		}

		static bool IsAutonomous(ChipType type)
		{
			return type is ChipType.Clock
				or ChipType.Pulse
				or ChipType.Key
				or ChipType.Buzzer
				or ChipType.Rom_256x16;
		}
	}
}
