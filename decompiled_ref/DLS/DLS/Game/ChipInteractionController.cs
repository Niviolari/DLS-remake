using System.Collections.Generic;
using DLS.Description;
using UnityEngine;

namespace DLS.Game;

public class ChipInteractionController
{
	private enum StraightLineMoveState
	{
		None,
		Horizontal,
		Vertical
	}

	public readonly Project project;

	public readonly List<IMoveable> SelectedElements;

	public List<WireInstance> DuplicatedWires;

	public WireInstance WireToPlace;

	private bool isPlacingNewElements;

	private float itemPlacementCurrVerticalSpacing;

	private bool newElementsAreDuplicatedElements;

	private Vector2 moveElementMouseStartPos;

	private IMoveable[] Obstacles;

	public Vector2 SelectionBoxStartPos;

	private StraightLineMoveState straightLineMoveState;

	private bool hasExittedMultiModeSincePlacementStart;

	public WireInstance wireToEdit;

	public int wireEditPointIndex;

	public bool wireEditCanInsertPoint;

	private Vector2 wireEditPointOld;

	public int wireEditPointSelectedIndex;

	public bool isMovingWireEditPoint;

	public DevChipInstance ActiveDevChip => null;

	public bool IsMovingSelection { get; private set; }

	public bool IsCreatingSelectionBox { get; private set; }

	public Vector2 SelectionBoxCentre
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Vector2 SelectionBoxSize
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public bool HasControl => false;

	private bool CanInteract => false;

	public bool IsCreatingWire => false;

	public bool IsPlacingElements => false;

	public bool IsPlacingElementOrCreatingWire => false;

	public bool IsPlacingOrMovingElementOrCreatingWire => false;

	public bool CanInteractWithPin => false;

	public bool CanInteractWithPinStateDisplay => false;

	public bool CanInteractWithPinHandle => false;

	public ChipInteractionController(Project project)
	{
	}

	public void Update()
	{
	}

	public bool CanInteractWithWire(WireInstance wire)
	{
		return false;
	}

	public bool CanCompleteWireConnection(WireInstance wireToConnectTo, out PinInstance endPin)
	{
		endPin = null;
		return false;
	}

	public bool CanCompleteWireConnection(PinInstance endPin, WireInstance wireToConnectTo = null)
	{
		return false;
	}

	public static bool IsSelected(IMoveable element)
	{
		return false;
	}

	public void Delete(IMoveable element)
	{
	}

	private void DeleteElements(List<IMoveable> elements, bool clearSelection = true)
	{
	}

	private void DeleteSelected()
	{
	}

	public void DeleteWire(WireInstance wire)
	{
	}

	public void ToggleDevPinState(DevPinInstance devPin, int bitIndex)
	{
	}

	private void HandleKeyboardInput()
	{
	}

	private void HandleMouseInput()
	{
	}

	private List<IMoveable> GetNonIncludedLinkedBusElements(List<IMoveable> elements)
	{
		return null;
	}

	private static void LinkDuplicatedBuses(List<IMoveable> duplicatedElements, IMoveable[] originalElements)
	{
	}

	private void DuplicateElements(List<IMoveable> elements)
	{
	}

	private void DuplicateSelectedElements()
	{
	}

	public void Select(IMoveable element, bool addToCurrentSelection = true)
	{
	}

	private void HandleRightMouseDown()
	{
	}

	private void HandleLeftMouseDown()
	{
	}

	private WireInstance.ConnectionInfo CreateWireToWireConnectionInfo(WireInstance wireToConnectTo, PinInstance pin)
	{
		return default;
	}

	private void StartPlacingWire(WireInstance.ConnectionInfo connectionInfo)
	{
	}

	private void FinishMovingElements()
	{
	}

	private void FinishPlacingNewElements()
	{
	}

	public void EnterWireEditMode(WireInstance wire)
	{
	}

	private void ExitWireEditMode()
	{
	}

	private void HandleLeftMouseUp()
	{
	}

	private void UpdatePositionsToMouse()
	{
	}

	private void StartMovingSelectedItems()
	{
	}

	private bool TryFinishPlacingWire()
	{
		return false;
	}

	private bool CanAddWirePoint()
	{
		return false;
	}

	public void StartPlacing(string name)
	{
	}

	public void StartPlacing(ChipDescription chipDescription)
	{
	}

	public IMoveable StartPlacing(ChipDescription chipDescription, Vector2 position, bool isDuplicating)
	{
		return null;
	}

	private void StartPlacing(IMoveable elementToPlace, Vector2 position, bool isDuplicating)
	{
	}

	private IMoveable CreateElementFromChipDescription(ChipDescription chipDescription)
	{
		return null;
	}

	private IMoveable CreateElementFromDuplicationSource(IMoveable duplicationSource)
	{
		return null;
	}

	public void CancelEverything()
	{
	}

	private void ClearSelection()
	{
	}

	private void CancelMovingSelectedItems()
	{
	}

	private void OnFinishedPlacingItems()
	{
	}

	private void CancelPlacingItems()
	{
	}

	private void OnFinishedOrCancelledPlacingItems()
	{
	}
}
