namespace DLS.Simulation;

public class SimPin
{
	public readonly int ID;

	public readonly SimChip parentChip;

	public readonly bool isInput;

	public uint State;

	public SimPin[] ConnectedTargetPins;

	public int lastUpdatedFrameIndex;

	public int latestSourceID;

	public int latestSourceParentChipID;

	public int numInputConnections;

	public int numInputsReceivedThisFrame;

	public bool FirstBitHigh => false;

	public SimPin(int id, bool isInput, SimChip parentChip)
	{
	}

	public void PropagateSignal()
	{
	}

	private void ReceiveInput(SimPin source)
	{
	}
}
