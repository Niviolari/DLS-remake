using Newtonsoft.Json;

namespace DLS.Description;

public struct StarredItem(string name, bool isCollection)
{
	public string Name = null;

	public bool IsCollection = false;

	[JsonIgnore]
	private string bottomBar_collectionDisplayNameOpen = null;

	[JsonIgnore]
	private string bottomBar_collectionDisplayNameClosed = null;

	public void CacheDisplayStrings()
	{
	}

	public string GetDisplayStringForBottomBar(bool open)
	{
		return null;
	}
}
