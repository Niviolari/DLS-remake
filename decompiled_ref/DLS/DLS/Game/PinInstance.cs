using DLS.Description;
using UnityEngine;

namespace DLS.Game;

public class PinInstance : IInteractable
{
	public readonly PinAddress Address;

	public readonly PinBitCount bitCount;

	public readonly bool IsBusPin;

	public readonly bool IsSourcePin;

	public readonly IMoveable parent;

	public uint State;

	public uint PlayerInputState;

	public PinColour Colour;

	private bool faceRight;

	public float LocalPosY;

	public string Name;

	public Vector2 ForwardDir
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public PinInstance(PinDescription desc, PinAddress address, IMoveable parent, bool isSourcePin)
	{
	}

	public Vector2 GetWorldPos()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void SetBusFlip(bool flipped)
	{
	}

	public Color GetColLow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Color GetColHigh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Color GetStateCol(int bitIndex, bool hover = false, bool canUsePlayerState = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
