using System.Collections.Generic;
using DLS.Description;
using UnityEngine;

namespace DLS.Game;

public class UndoController
{
	private class MoveUndoAction : UndoAction
	{
		public int[] subChipIDs;

		public Vector2[] originalPositions;

		public Vector2[] newPositions;

		public Vector2[] wireMoveOffsets;

		public void Trigger(bool undo, DevChipInstance devChip)
		{
		}
	}

	private class WireExistenceAction : UndoAction
	{
		public WireDescription wireDescription;

		public int wireIndex;

		public bool isDeleteAction;

		public FullWireState fullWireStateBeforeDelete;

		public void Trigger(bool undo, DevChipInstance devChip)
		{
		}
	}

	private class FullWireState
	{
		public WireDescription[] wireDescriptions;

		public bool[] createFlags;

		public void Restore(DevChipInstance devChip)
		{
		}
	}

	private class ElementExistenceAction : UndoAction
	{
		public string[] chipNames;

		public SubChipDescription[] subchipDescriptions;

		public PinDescription[] pinDescriptions;

		public bool[] pinInInputFlags;

		public FullWireState wireStateBeforeDelete;

		public bool isDeleteAction;

		public void Trigger(bool undo, DevChipInstance devChip)
		{
		}
	}

	private class UndoAction
	{
	}

	private readonly List<UndoAction> undoHistory;

	private int undoIndex;

	private readonly DevChipInstance devChip;

	public UndoController(DevChipInstance devChip)
	{
	}

	public void Clear()
	{
	}

	public void TryUndo()
	{
	}

	public void TryRedo()
	{
	}

	public void RecordAddWire(WireInstance wire)
	{
	}

	public void RecordDeleteWire(WireInstance wire)
	{
	}

	private void RecordAddOrDeleteWire(WireInstance wire, bool delete)
	{
	}

	public void RecordMoveElements(List<IMoveable> movedElements)
	{
	}

	public void RecordDeleteElements(List<IMoveable> deletedElements)
	{
	}

	public void RecordAddElements(List<IMoveable> addedElements, bool hasWires)
	{
	}

	private void RecordAddOrDeleteElements(List<IMoveable> elements, bool delete, bool hasWires)
	{
	}

	private static FullWireState CreateFullWireState(DevChipInstance devChip, HashSet<WireInstance> wiresThatWillBeDeleted)
	{
		return null;
	}

	private void RecordUndoAction(UndoAction action)
	{
	}

	private void UndoRedo(UndoAction action, bool undo)
	{
	}
}
