using System.Runtime.CompilerServices;
using DLS.Description;
using Seb.Types;
using UnityEngine;

namespace DLS.Game;

public class DevPinInstance : IMoveable, IInteractable
{
	public readonly PinBitCount BitCount;

	public readonly char[] decimalDisplayCharBuffer;

	public readonly Vector2 faceDir;

	public readonly bool IsInputPin;

	public readonly string Name;

	public readonly PinInstance Pin;

	public readonly Vector2Int StateGridDimensions;

	public readonly Vector2 StateGridSize;

	public PinValueDisplayMode pinValueDisplayMode;

	public Vector2 HandlePosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Vector2 StateDisplayPosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Vector2 PinPosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Vector2 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 MoveStartPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 StraightLineReferencePoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int ID { get; }

	public bool IsSelected { get; set; }

	public bool HasReferencePointForStraightLineMovement { get; set; }

	public bool IsValidMovePos { get; set; }

	public Bounds2D SelectionBoundingBox => default;

	public Bounds2D BoundingBox => default;

	public Vector2 SnapPoint
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public DevPinInstance(PinDescription pinDescription, bool isInput)
	{
	}

	public bool ShouldBeIncludedInSelectionBox(Vector2 selectionCentre, Vector2 selectionSize)
	{
		return false;
	}

	public int GetStateDecimalDisplayValue()
	{
		return 0;
	}

	private Bounds2D CreateBoundingBox(float pad)
	{
		return default;
	}

	public float BoundsHeight()
	{
		return 0f;
	}

	public Vector2 GetHandleSize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void ToggleState(int bitIndex)
	{
	}

	public bool PointIsInStateIndicatorBounds(Vector2 point)
	{
		return false;
	}
}
