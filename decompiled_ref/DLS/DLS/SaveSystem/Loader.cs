using DLS.Description;
using DLS.Game;

namespace DLS.SaveSystem;

public static class Loader
{
	public static AppSettings LoadAppSettings()
	{
		return default;
	}

	public static Project LoadProject(string projectName)
	{
		return null;
	}

	public static bool ProjectExists(string projectName)
	{
		return false;
	}

	public static ProjectDescription LoadProjectDescription(string projectName)
	{
		return default;
	}

	public static ProjectDescription[] LoadAllProjectDescriptions()
	{
		return null;
	}

	private static ChipLibrary LoadChipLibrary(ProjectDescription projectDescription)
	{
		return null;
	}
}
