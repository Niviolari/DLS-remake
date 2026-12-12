using DLS.Description;

namespace DLS.Simulation;

public class SimChip
{
	public readonly ChipType ChipType;

	public readonly int ID;

	public readonly uint[] InternalState;

	public readonly bool IsBuiltin;

	public SimPin[] InputPins;

	public int numConnectedInputs;

	public int numInputsReady;

	public SimPin[] OutputPins;

	public SimChip[] SubChips;

	public SimChip()
	{
	}

	public SimChip(ChipDescription desc, int id, uint[] internalState, SimChip[] subChips)
	{
	}

	public void UpdateInternalState(uint[] source)
	{
	}

	public void Sim_PropagateInputs()
	{
	}

	public void Sim_PropagateOutputs()
	{
	}

	public bool Sim_IsReady()
	{
		return false;
	}

	public (bool, SimChip) TryGetSubChipFromID(int id)
	{
		return default;
	}

	public SimChip GetSubChipFromID(int id)
	{
		return null;
	}

	public (SimPin, SimChip) GetSimPinFromAddressWithChip(PinAddress address)
	{
		return default;
	}

	public SimPin GetSimPinFromAddress(PinAddress address)
	{
		return null;
	}

	public void RemoveSubChip(int id)
	{
	}

	public void AddPin(SimPin pin, bool isInput)
	{
	}

	private static SimPin CreateSimPinFromDescription(PinDescription desc, bool isInput, SimChip parent)
	{
		return null;
	}

	public void RemovePin(int removePinID)
	{
	}

	public void AddSubChip(SimChip subChip)
	{
	}

	public void AddConnection(PinAddress sourcePinAddress, PinAddress targetPinAddress)
	{
	}

	public void RemoveConnection(PinAddress sourcePinAddress, PinAddress targetPinAddress)
	{
	}
}
