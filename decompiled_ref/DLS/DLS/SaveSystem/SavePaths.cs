namespace DLS.SaveSystem;

public static class SavePaths
{
	public static readonly string dataPath_Build;

	private static readonly string dataPath_Editor;

	public static readonly string AllData;

	public static readonly string ProjectsPath;

	public static readonly string DeletedProjectsPath;

	public static readonly string AppSettingsPath;

	public static void EnsureDirectoryExists(string directoryPath)
	{
	}

	public static string GetProjectPath(string projectName)
	{
		return null;
	}

	public static string GetChipsPath(string projectName)
	{
		return null;
	}

	public static string GetDeletedChipsPath(string projectName)
	{
		return null;
	}

	public static string GetProjectDescriptionPath(string projectName)
	{
		return null;
	}
}
