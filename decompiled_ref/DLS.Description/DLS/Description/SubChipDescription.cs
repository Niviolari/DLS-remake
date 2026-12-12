using UnityEngine;

namespace DLS.Description;

public struct SubChipDescription(string name, int id, string label, Vector2 position, OutputPinColourInfo[] outputPinColInfo, uint[] internalData = null)
{
	public string Name = null;

	public int ID = 0;

	public string Label = null;

	public Vector2 Position = default;

	public OutputPinColourInfo[] OutputPinColourInfo = null;

	public uint[] InternalData = null;
}
