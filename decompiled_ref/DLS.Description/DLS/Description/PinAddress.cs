namespace DLS.Description;

public struct PinAddress(int pinOwnerID, int pinID)
{
	public int PinID = 0;

	public int PinOwnerID = 0;

	public static bool Equals(PinAddress a, PinAddress b)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
