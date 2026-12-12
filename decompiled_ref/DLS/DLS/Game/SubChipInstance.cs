using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DLS.Description;
using Seb.Types;
using UnityEngine;

namespace DLS.Game;

public class SubChipInstance : IMoveable, IInteractable
{
	public readonly PinInstance[] AllPins;

	public readonly ChipType ChipType;

	public readonly ChipDescription Description;

	public readonly List<DisplayInstance> Displays;

	public readonly SubChipDescription InitialSubChipDesc;

	public readonly PinInstance[] InputPins;

	public readonly uint[] InternalData;

	public readonly bool IsBus;

	public readonly Vector2 MinSize;

	public readonly string MultiLineName;

	public readonly PinInstance[] OutputPins;

	public string activationKeyString;

	public string Label;

	public int LinkedBusPairID => 0;

	public bool BusIsFlipped => false;

	public Vector2 Size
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

	public Bounds2D BoundingBox => default;

	public Bounds2D SelectionBoundingBox => default;

	public Vector2 SnapPoint
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public SubChipInstance(ChipDescription description, SubChipDescription subChipDesc)
	{
	}

	public bool ShouldBeIncludedInSelectionBox(Vector2 selectionCentre, Vector2 selectionSize)
	{
		return false;
	}

	public void SetLinkedBusPair(SubChipInstance busPair)
	{
	}

	public void SetKeyChipActivationChar(char c)
	{
	}

	public void UpdatePinLayout()
	{
	}

	private void CalculatePinLayout(PinInstance[] pins)
	{
	}

	public static float MinChipHeightForPins(PinDescription[] inputs, PinDescription[] outputs)
	{
		return 0f;
	}

	public static float MinChipHeightForPins(PinDescription[] pins)
	{
		return 0f;
	}

	public static (float, float[]) CalculateDefaultPinLayout(PinBitCount[] pins)
	{
		return default;
	}

	private static List<DisplayInstance> CreateDisplayInstances(ChipDescription chipDesc)
	{
		return null;
	}

	private static DisplayInstance CreateDisplayInstance(DisplayDescription displayDesc, ChipDescription chipDesc)
	{
		return null;
	}

	private static ChipDescription GetDescriptionOfDisplayedSubChip(ChipDescription chipDesc, int subchipID)
	{
		return null;
	}

	private Bounds2D CreateBoundingBox(float pad)
	{
		return default;
	}

	public static Vector2 CalculateMinChipSize(PinDescription[] inputPins, PinDescription[] outputPins, string unformattedName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static float PinHeightFromBitCount(PinBitCount bitCount)
	{
		return 0f;
	}

	private static string CreateMultiLineName(string name)
	{
		return null;
	}

	public void FlipBus()
	{
	}

	private void LoadOutputPinColours(OutputPinColourInfo[] cols)
	{
	}
}
