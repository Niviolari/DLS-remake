using System.Collections.Generic;
using DLS.Description;

namespace DLS.Game;

public class ChipLibrary
{
	public readonly List<ChipDescription> allChips;

	private readonly HashSet<string> builtinChipNames;

	private readonly Dictionary<string, ChipDescription> descriptionFromNameLookup;

	private readonly List<ChipDescription> hiddenChips;

	public ChipLibrary(ChipDescription[] customChips, ChipDescription[] builtinChips)
	{
	}

	private void RebuildChipDescriptionLookup()
	{
	}

	public bool IsBuiltinChip(string name)
	{
		return false;
	}

	public bool HasChip(string name)
	{
		return false;
	}

	public ChipDescription GetChipDescription(string name)
	{
		return null;
	}

	public bool TryGetChipDescription(string name, out ChipDescription description)
	{
		description = null;
		return false;
	}

	public void RemoveChip(string chipName)
	{
	}

	public void NotifyChipSaved(ChipDescription description)
	{
	}

	public void NotifyChipRenamed(ChipDescription description, string nameOld)
	{
	}

	public string[] GetAllCustomChipNames()
	{
		return null;
	}

	public ChipDescription[] GetDirectParentChips(string chipName)
	{
		return null;
	}

	private void AddChipToLibrary(ChipDescription description, bool hidden = false)
	{
	}
}
