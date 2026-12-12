using DLS.Description;

namespace DLS.Simulation.Matrix
{
	// Built-in chip implementations operating directly on flat arrays.
	internal static class SimKernels
	{
		public static bool MustProcessEveryFrame(ChipType type)
		{
			return type is ChipType.Clock
				or ChipType.Pulse
				or ChipType.Key
				or ChipType.Buzzer
				or ChipType.Rom_256x16;
		}

		public static void Process(SimGraph graph, int node, int frame, int stepsPerClockTransition, SimAudio audio)
		{
			ChipType type = graph.NodeTypes[node];
			uint[] internalState = graph.NodeInternalStates[node];

			switch (type)
			{
				// ---- Process Built-in chips ----
				case ChipType.Nand:
				{
					uint nandOp = 1 ^ (In(graph, node, 0) & In(graph, node, 1));
					SetOut(graph, node, 0, (ushort)(nandOp & 1));
					break;
				}
				case ChipType.Clock:
				{
					bool high = stepsPerClockTransition != 0 && ((frame / stepsPerClockTransition) & 1) == 0;
					int outPin = OutPin(graph, node, 0);
					PinState.Set(ref graph.PinStates[outPin], high ? PinState.LogicHigh : PinState.LogicLow);
					break;
				}
				case ChipType.Pulse:
				{
					const int pulseDurationIndex = 0;
					const int pulseTicksRemainingIndex = 1;
					const int pulseInputOldIndex = 2;

					uint inputState = In(graph, node, 0);
					bool pulseInputHigh = PinState.FirstBitHigh(inputState);
					uint pulseTicksRemaining = internalState[pulseTicksRemainingIndex];

					if (pulseTicksRemaining == 0)
					{
						bool isRisingEdge = pulseInputHigh && internalState[pulseInputOldIndex] == 0;
						if (isRisingEdge)
						{
							pulseTicksRemaining = internalState[pulseDurationIndex];
							internalState[pulseTicksRemainingIndex] = pulseTicksRemaining;
						}
					}

					uint outputState = PinState.LogicLow;
					if (pulseTicksRemaining > 0)
					{
						internalState[pulseTicksRemainingIndex]--;
						outputState = PinState.LogicHigh;
					}
					else if (PinState.GetTristateFlags(inputState) != 0)
					{
						PinState.SetAllDisconnected(ref outputState);
					}

					SetOut(graph, node, 0, outputState);
					internalState[pulseInputOldIndex] = pulseInputHigh ? 1u : 0;

					break;
				}
				case ChipType.Split_4To1Bit:
				{
					uint inState4Bit = In(graph, node, 0);
					SetOut(graph, node, 0, (inState4Bit >> 3) & PinState.SingleBitMask);
					SetOut(graph, node, 1, (inState4Bit >> 2) & PinState.SingleBitMask);
					SetOut(graph, node, 2, (inState4Bit >> 1) & PinState.SingleBitMask);
					SetOut(graph, node, 3, (inState4Bit >> 0) & PinState.SingleBitMask);
					break;
				}
				case ChipType.Merge_1To4Bit:
				{
					uint stateA = In(graph, node, 3) & PinState.SingleBitMask; // lsb
					uint stateB = In(graph, node, 2) & PinState.SingleBitMask;
					uint stateC = In(graph, node, 1) & PinState.SingleBitMask;
					uint stateD = In(graph, node, 0) & PinState.SingleBitMask;
					SetOut(graph, node, 0, stateA | stateB << 1 | stateC << 2 | stateD << 3);
					break;
				}
				case ChipType.Merge_1To8Bit:
				{
					uint stateA = In(graph, node, 7) & PinState.SingleBitMask; // lsb
					uint stateB = In(graph, node, 6) & PinState.SingleBitMask;
					uint stateC = In(graph, node, 5) & PinState.SingleBitMask;
					uint stateD = In(graph, node, 4) & PinState.SingleBitMask;
					uint stateE = In(graph, node, 3) & PinState.SingleBitMask;
					uint stateF = In(graph, node, 2) & PinState.SingleBitMask;
					uint stateG = In(graph, node, 1) & PinState.SingleBitMask;
					uint stateH = In(graph, node, 0) & PinState.SingleBitMask;
					SetOut(graph, node, 0, stateA | stateB << 1 | stateC << 2 | stateD << 3 | stateE << 4 | stateF << 5 | stateG << 6 | stateH << 7);
					break;
				}
				case ChipType.Merge_4To8Bit:
				{
					uint in4A = In(graph, node, 0);
					uint in4B = In(graph, node, 1);
					int outPin = OutPin(graph, node, 0);
					PinState.Set8BitFrom4BitSources(ref graph.PinStates[outPin], in4B, in4A);
					break;
				}
				case ChipType.Split_8To4Bit:
				{
					uint in8 = In(graph, node, 0);
					int outPinA = OutPin(graph, node, 0);
					int outPinB = OutPin(graph, node, 1);
					PinState.Set4BitFrom8BitSource(ref graph.PinStates[outPinA], in8, false);
					PinState.Set4BitFrom8BitSource(ref graph.PinStates[outPinB], in8, true);
					break;
				}
				case ChipType.Split_8To1Bit:
				{
					uint in8 = In(graph, node, 0);
					SetOut(graph, node, 0, (in8 >> 7) & PinState.SingleBitMask);
					SetOut(graph, node, 1, (in8 >> 6) & PinState.SingleBitMask);
					SetOut(graph, node, 2, (in8 >> 5) & PinState.SingleBitMask);
					SetOut(graph, node, 3, (in8 >> 4) & PinState.SingleBitMask);
					SetOut(graph, node, 4, (in8 >> 3) & PinState.SingleBitMask);
					SetOut(graph, node, 5, (in8 >> 2) & PinState.SingleBitMask);
					SetOut(graph, node, 6, (in8 >> 1) & PinState.SingleBitMask);
					SetOut(graph, node, 7, (in8 >> 0) & PinState.SingleBitMask);
					break;
				}
				case ChipType.TriStateBuffer:
				{
					uint dataPin = In(graph, node, 0);
					uint enablePin = In(graph, node, 1);
					int outPin = OutPin(graph, node, 0);

					if (PinState.FirstBitHigh(enablePin))
					{
						graph.PinStates[outPin] = dataPin;
					}
					else
					{
						PinState.SetAllDisconnected(ref graph.PinStates[outPin]);
					}

					break;
				}
				case ChipType.Key:
				{
					bool isHeld = SimKeyboardHelper.KeyIsHeld((char)internalState[0]);
					SetOut(graph, node, 0, isHeld ? PinState.LogicHigh : PinState.LogicLow);
					break;
				}
				case ChipType.DisplayRGB:
				{
					const int addressSpace = 256;
					uint addressPin = In(graph, node, 0);
					uint redPin = In(graph, node, 1);
					uint greenPin = In(graph, node, 2);
					uint bluePin = In(graph, node, 3);
					uint resetPin = In(graph, node, 4);
					uint writePin = In(graph, node, 5);
					uint refreshPin = In(graph, node, 6);
					uint clockPin = In(graph, node, 7);

					// Detect clock rising edge
					bool clockHigh = PinState.FirstBitHigh(clockPin);
					int clockIndex = internalState.Length - 1;
					bool isRisingEdge = clockHigh && internalState[clockIndex] == 0;
					internalState[clockIndex] = clockHigh ? 1u : 0;

					if (isRisingEdge)
					{
						// Clear back buffer
						if (PinState.FirstBitHigh(resetPin))
						{
							for (int i = 0; i < addressSpace; i++)
							{
								internalState[i + addressSpace] = 0;
							}
						}
						// Write to back-buffer
						else if (PinState.FirstBitHigh(writePin))
						{
							int addressIndex = PinState.GetBitStates(addressPin) + addressSpace;
							uint data = (uint)(PinState.GetBitStates(redPin) | (PinState.GetBitStates(greenPin) << 4) | (PinState.GetBitStates(bluePin) << 8));
							internalState[addressIndex] = data;
						}

						// Copy back-buffer to display buffer
						if (PinState.FirstBitHigh(refreshPin))
						{
							for (int i = 0; i < addressSpace; i++)
							{
								internalState[i] = internalState[i + addressSpace];
							}
						}
					}

					// Output current pixel colour
					uint colData = internalState[PinState.GetBitStates(addressPin)];
					SetOut(graph, node, 0, (ushort)((colData >> 0) & 0b1111)); // red
					SetOut(graph, node, 1, (ushort)((colData >> 4) & 0b1111)); // green
					SetOut(graph, node, 2, (ushort)((colData >> 8) & 0b1111)); // blue

					break;
				}
				case ChipType.DisplayDot:
				{
					const int addressSpace = 256;
					uint addressPin = In(graph, node, 0);
					uint pixelInputPin = In(graph, node, 1);
					uint resetPin = In(graph, node, 2);
					uint writePin = In(graph, node, 3);
					uint refreshPin = In(graph, node, 4);
					uint clockPin = In(graph, node, 5);

					// Detect clock rising edge
					bool clockHigh = PinState.FirstBitHigh(clockPin);
					int clockIndex = internalState.Length - 1;
					bool isRisingEdge = clockHigh && internalState[clockIndex] == 0;
					internalState[clockIndex] = clockHigh ? 1u : 0;

					if (isRisingEdge)
					{
						// Clear back buffer
						if (PinState.FirstBitHigh(resetPin))
						{
							for (int i = 0; i < addressSpace; i++)
							{
								internalState[i + addressSpace] = 0;
							}
						}
						// Write to back-buffer
						else if (PinState.FirstBitHigh(writePin))
						{
							int addressIndex = PinState.GetBitStates(addressPin) + addressSpace;
							uint data = PinState.GetBitStates(pixelInputPin);
							internalState[addressIndex] = data;
						}

						// Copy back-buffer to display buffer
						if (PinState.FirstBitHigh(refreshPin))
						{
							for (int i = 0; i < addressSpace; i++)
							{
								internalState[i] = internalState[i + addressSpace];
							}
						}
					}

					// Output current pixel colour
					ushort pixelState = (ushort)internalState[PinState.GetBitStates(addressPin)];
					SetOut(graph, node, 0, pixelState);

					break;
				}
				case ChipType.dev_Ram_8Bit:
				{
					uint addressPin = In(graph, node, 0);
					uint dataPin = In(graph, node, 1);
					uint writeEnablePin = In(graph, node, 2);
					uint resetPin = In(graph, node, 3);
					uint clockPin = In(graph, node, 4);

					// Detect clock rising edge
					bool clockHigh = PinState.FirstBitHigh(clockPin);
					int clockIndex = internalState.Length - 1;
					bool isRisingEdge = clockHigh && internalState[clockIndex] == 0;
					internalState[clockIndex] = clockHigh ? 1u : 0;

					// Write/Reset on rising edge
					if (isRisingEdge)
					{
						if (PinState.FirstBitHigh(resetPin))
						{
							for (int i = 0; i < 256; i++)
							{
								internalState[i] = 0;
							}
						}
						else if (PinState.FirstBitHigh(writeEnablePin))
						{
							internalState[PinState.GetBitStates(addressPin)] = PinState.GetBitStates(dataPin);
						}
					}

					// Output data at current address
					SetOut(graph, node, 0, (ushort)internalState[PinState.GetBitStates(addressPin)]);

					break;
				}
				case ChipType.Rom_256x16:
				{
					const int byteMask = 0b11111111;
					int address = PinState.GetBitStates(In(graph, node, 0));
					uint data = internalState[address];
					SetOut(graph, node, 0, (ushort)((data >> 8) & byteMask));
					SetOut(graph, node, 1, (ushort)(data & byteMask));
					break;
				}
				case ChipType.Buzzer:
				{
					int freqIndex = PinState.GetBitStates(In(graph, node, 0));
					int volumeIndex = PinState.GetBitStates(In(graph, node, 1));
					audio?.RegisterNote(freqIndex, (uint)volumeIndex);
					break;
				}
				// ---- Bus types ----
				default:
				{
					if (ChipTypeHelper.IsBusOriginType(type))
					{
						int outPin = OutPin(graph, node, 0);
						PinState.Set(ref graph.PinStates[outPin], In(graph, node, 0));
					}

					break;
				}
			}
		}

		static uint In(SimGraph graph, int node, int index)
		{
			return graph.PinStates[graph.NodeInputPins[graph.NodeInputPinStart[node] + index]];
		}

		static int OutPin(SimGraph graph, int node, int index)
		{
			return graph.NodeOutputPins[graph.NodeOutputPinStart[node] + index];
		}

		static void SetOut(SimGraph graph, int node, int index, uint value)
		{
			graph.PinStates[OutPin(graph, node, index)] = value;
		}
	}
}
