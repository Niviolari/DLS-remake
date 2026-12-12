using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using DLS.Description;
using DLS.Game;

namespace DLS.Simulation;

public static class Simulator
{
	private struct SimModifyCommand
	{
		public enum ModificationType
		{
			AddSubchip,
			RemoveSubChip,
			AddConnection,
			RemoveConnection,
			AddPin,
			RemovePin
		}

		public ModificationType type;

		public SimChip modifyTarget;

		public ChipDescription chipDesc;

		public ChipLibrary lib;

		public int subChipID;

		public uint[] subChipInternalData;

		public PinAddress sourcePinAddress;

		public PinAddress targetPinAddress;

		public SimPin simPinToAdd;

		public bool pinIsInputPin;

		public int removePinID;

		public int removeSubChipID;
	}

	public static readonly Random rng;

	private static readonly Stopwatch stopwatch;

	public static int stepsPerClockTransition;

	public static int simulationFrame;

	private static uint pcg_rngState;

	public static bool needsOrderPass;

	public static bool canDynamicReorderThisFrame;

	private static SimChip prevRootSimChip;

	private static double elapsedSecondsOld;

	private static double deltaTime;

	private static SimAudio audioState;

	private static readonly ConcurrentQueue<SimModifyCommand> modificationQueue;

	public static void RunSimulationStep(SimChip rootSimChip, DevPinInstance[] inputPins, SimAudio audioState)
	{
	}

	public static void UpdateInPausedState()
	{
	}

	private static void UpdateAudioState()
	{
	}

	private static void StepChip(SimChip chip)
	{
	}

	private static void StepChipReorder(SimChip chip)
	{
	}

	private static int ChooseNextSubChip(SimChip[] subChips, int num)
	{
		return 0;
	}

	public static void UpdateKeyboardInputFromMainThread()
	{
	}

	public static bool RandomBool()
	{
		return false;
	}

	private static void ProcessBuiltinChip(SimChip chip)
	{
	}

	public static SimChip BuildSimChip(ChipDescription chipDesc, ChipLibrary library)
	{
		return null;
	}

	public static SimChip BuildSimChip(ChipDescription chipDesc, ChipLibrary library, int subChipID, uint[] internalState)
	{
		return null;
	}

	private static SimChip BuildSimChipRecursive(ChipDescription chipDesc, ChipLibrary library, int subChipID, uint[] internalState)
	{
		return null;
	}

	public static void AddPin(SimChip simChip, int pinID, bool isInputPin)
	{
	}

	public static void RemovePin(SimChip simChip, int pinID)
	{
	}

	public static void AddSubChip(SimChip simChip, ChipDescription desc, ChipLibrary chipLibrary, int subChipID, uint[] subChipInternalData)
	{
	}

	public static void AddConnection(SimChip simChip, PinAddress source, PinAddress target)
	{
	}

	public static void RemoveConnection(SimChip simChip, PinAddress source, PinAddress target)
	{
	}

	public static void RemoveSubChip(SimChip simChip, int id)
	{
	}

	public static void ApplyModifications()
	{
	}

	public static void Reset()
	{
	}
}
