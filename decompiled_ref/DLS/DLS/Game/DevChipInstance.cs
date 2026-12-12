using System.Collections.Generic;
using DLS.Description;
using DLS.Simulation;

namespace DLS.Game;

public class DevChipInstance
{
	public readonly List<IMoveable> Elements;

	public readonly List<WireInstance> Wires;

	public readonly UndoController UndoController;

	public readonly HashSet<string> AllParentChipNames;

	public ChipDescription LastSavedDescription;

	private DevPinInstance[] inputPins_cached;

	private bool elementsModifiedSinceLastArrayUpdate;

	public SimChip SimChip;

	private bool hasSimChip;

	public string ChipName => null;

	public void SetSimChip(SimChip simChip)
	{
	}

	public void RebuildSimulation()
	{
	}

	public DevPinInstance[] GetInputPins()
	{
		return null;
	}

	public static (DevChipInstance, bool) LoadFromDescriptionTest(ChipDescription description, ChipLibrary library)
	{
		return default;
	}

	public static (WireInstance, bool) TryLoadWireFromDescription(WireDescription wireDescription, int wireIndex, DevChipInstance instance, IList<WireInstance> allWires)
	{
		return default;
	}

	public bool CanAddSubchip(string subchipName)
	{
		return false;
	}

	public void DeleteSubchipsByName(string removeName)
	{
	}

	public void NotifySaved(ChipDescription savedDescription)
	{
	}

	public void AddNewSubChip(SubChipInstance subChip, bool isLoading)
	{
	}

	public void AddNewDevPin(DevPinInstance pin, bool isLoadingFromFile)
	{
	}

	public void AddWire(WireInstance wire, bool isLoading, int insertIndex = -1)
	{
	}

	private void AddElement(IMoveable element)
	{
	}

	private void RemoveElement(IMoveable element)
	{
	}

	public void DeleteDevPin(DevPinInstance devPin)
	{
	}

	public void DeleteWire(WireInstance wireToDelete)
	{
	}

	private void DeleteWiresAttachedToPin(PinInstance pin)
	{
	}

	public bool DeleteWiresAttachedToPinOfSubChip(int pinID)
	{
		return false;
	}

	public void GetWiresAttachedToElement(int elementID, HashSet<WireInstance> set)
	{
	}

	public void DeleteWiresAttachedToElement(int elementID)
	{
	}

	public void DeleteSubChip(SubChipInstance subChip)
	{
	}

	public bool TryDeleteSubChipByID(int id)
	{
		return false;
	}

	public bool TryDeleteDevPinByID(int id)
	{
		return false;
	}

	public bool TryGetSubChipByID(int id, out SubChipInstance subchip)
	{
		subchip = null;
		return false;
	}

	public void UpdateStateFromSim(SimChip simChip, bool updateInputPins)
	{
	}

	private PinInstance TryFindPinFromSimPinSource(SimChip simChip, SimPin simPin)
	{
		return null;
	}

	public bool TryFindPin(PinAddress address, out PinInstance pinInstance)
	{
		pinInstance = null;
		return false;
	}

	public static bool TryFindPin(List<IMoveable> elements, PinAddress address, out PinInstance pinInstance)
	{
		pinInstance = null;
		return false;
	}

	public void NotifyConnectedWiresPointsInserted(WireInstance wire, int insertIndex, float insertPointT, int numPoints)
	{
	}

	public IEnumerable<SubChipInstance> GetSubchips()
	{
		return null;
	}

	public IEnumerable<DevPinInstance> GetOutputPins()
	{
		return null;
	}

	private void RegenerateParentChipNamesHash()
	{
	}

	private void GetAllParentChipNames(string name, ChipLibrary library, HashSet<string> hashset)
	{
	}
}
