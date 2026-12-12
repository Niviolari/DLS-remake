using UnityEngine;

namespace DLS.Description;

public struct PinDescription(string name, int id, Vector2 position, PinBitCount bitCount, PinColour colour, PinValueDisplayMode valueDisplayMode)
{
	public string Name = null;

	public int ID = 0;

	public Vector2 Position = default;

	public PinBitCount BitCount = (PinBitCount)0;

	public PinColour Colour = PinColour.Red;

	public PinValueDisplayMode ValueDisplayMode = PinValueDisplayMode.Off;
}
