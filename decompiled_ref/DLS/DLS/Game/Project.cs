using System.Collections.Generic;
using DLS.Description;
using DLS.Simulation;

namespace DLS.Game;

public class Project
{
	public enum SaveMode
	{
		Normal,
		Rename,
		SaveAs
	}

	public static Project ActiveProject;

	public readonly ChipLibrary chipLibrary;

	public ChipInteractionController controller;

	public ProjectDescription description;

	public bool PinNameDisplayIsTabToggledOn;

	public readonly Stack<DevChipInstance> chipViewStack;

	public string viewedChipsString;

	private DevChipInstance editModeChip;

	public AudioState audioState;

	private static readonly bool debug_logSimTime;

	private static readonly bool debug_runSimMainThread;

	private bool simThreadActive;

	public bool advanceSingleSimStep;

	public int simPausedSingleStepCounter;

	private int mainThreadFrameCount;

	private DevPinInstance[] inputPins;

	public bool ShowGrid => false;

	private SimChip ViewedSimChip => null;

	public DevChipInstance ViewedChip => null;

	public bool CanEditViewedChip => false;

	public string ActiveDevChipName => null;

	public bool ChipHasBeenSavedBefore => false;

	public int targetTicksPerSecond => 0;

	public int stepsPerClockTransition => 0;

	public bool simPaused => false;

	public double simAvgTicksPerSec { get; private set; }

	public SimChip rootSimChip => null;

	public bool AlwaysDrawDevPinNames => false;

	public bool AlwaysDrawSubChipPinNames => false;

	public bool ShouldSnapToGrid => false;

	public bool ForceStraightWires => false;

	public Project(ProjectDescription description, ChipLibrary chipLibrary)
	{
	}

	public void Update()
	{
	}

	public void StartSimulation()
	{
	}

	public void EnterViewMode(SubChipInstance subchip)
	{
	}

	public void ReturnToPreviousViewedChip()
	{
	}

	private bool AlwaysDrawPinNames(int prefIndex)
	{
		return false;
	}

	private void HandleProjectInput()
	{
	}

	private void UpdateViewedChipsString()
	{
	}

	public void SaveFromDescription(ChipDescription saveChipDescription, SaveMode saveMode = SaveMode.Normal)
	{
	}

	public bool ActiveChipHasUnsavedChanges()
	{
		return false;
	}

	public void CreateBlankDevChip()
	{
	}

	public void LoadDevChipOrCreateNewIfDoesntExist(string chipName)
	{
	}

	private void SetNewActiveDevChip(DevChipInstance devChip)
	{
	}

	public void NotifyKeyChipBindingChanged(SubChipInstance keyChip, char newKey)
	{
	}

	public void NotifyPulseWidthChanged(SubChipInstance chip, uint widthNew)
	{
	}

	public void NotifyRomContentsEdited(SubChipInstance romChip)
	{
	}

	public void NotifyLEDColourChanged(SubChipInstance ledChip, uint colIndex)
	{
	}

	public void DeleteChip(string chipToDeleteName)
	{
	}

	private bool ChipContainsSubchipIndirectly(DevChipInstance devChip, string targetSubchip)
	{
		return false;
	}

	private bool ChipContainsSubchipDirectlyOrIndirectly(ChipDescription descRoot, string targetSubchip)
	{
		return false;
	}

	private bool ChipContainsSubChipDirectly(DevChipInstance chip, string targetName)
	{
		return false;
	}

	private void UpdateAndSaveAffectedChips(ChipDescription root_desc, ChipDescription root_descNew, bool willDelete)
	{
	}

	public void ToggleGridDisplay()
	{
	}

	public void NotifyExit()
	{
	}

	private void SimThread()
	{
	}

	private void Debug_RunMainThreadSimStep()
	{
	}

	public void UpdateAndSaveProjectDescription()
	{
	}

	public void UpdateAndSaveProjectDescription(ProjectDescription editedProjectDesc)
	{
	}

	public void SaveCurrentProjectDescription()
	{
	}

	public void RenameCollection(int collectionIndex, string nameNew, bool autoSave = true)
	{
	}

	public void RenameStarred(string nameNew, string nameOld, bool isCollection, bool autoSave = true)
	{
	}

	public void SetStarred(string chipName, bool star, bool isCollection, bool autoSave = true)
	{
	}

	private void EnsureChipRenamedInCollections(string chipNameOld, string chipNameNew)
	{
	}

	private void EnsureChipRemovedFromCollections(string chipNameToRemove)
	{
	}
}
