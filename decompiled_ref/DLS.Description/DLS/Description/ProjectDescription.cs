using System;
using System.Collections.Generic;

namespace DLS.Description;

public struct ProjectDescription
{
	public string ProjectName;

	public string DLSVersion_LastSaved;

	public string DLSVersion_EarliestCompatible;

	public DateTime CreationTime;

	public DateTime LastSaveTime;

	public int Prefs_MainPinNamesDisplayMode;

	public int Prefs_ChipPinNamesDisplayMode;

	public int Prefs_GridDisplayMode;

	public int Prefs_Snapping;

	public int Prefs_StraightWires;

	public bool Prefs_SimPaused;

	public int Prefs_SimTargetStepsPerSecond;

	public int Prefs_SimStepsPerClockTick;

	public string[] AllCustomChipNames;

	public List<StarredItem> StarredList;

	public List<ChipCollection> ChipCollections;

	public bool IsStarred(string chipName, bool isCollection)
	{
		return false;
	}
}
