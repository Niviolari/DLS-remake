using UnityEngine;

namespace DLS.Description;

public struct DisplayDescription(int subChipID, Vector2 position, float scale)
{
	public int SubChipID = 0;

	public Vector2 Position = default;

	public float Scale = 0f;
}
