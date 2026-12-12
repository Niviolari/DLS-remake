using System.Collections.Generic;
using Newtonsoft.Json;

namespace DLS.Description;

public class ChipCollection
{
	public readonly List<string> Chips;

	[JsonIgnore]
	private string displayName_closed;

	[JsonIgnore]
	private string displayName_empty;

	[JsonIgnore]
	private string displayName_open;

	public bool IsToggledOpen;

	public string Name;

	public ChipCollection(string name, params string[] chips)
	{
	}

	public void UpdateDisplayStrings()
	{
	}

	public string GetDisplayString()
	{
		return null;
	}
}
