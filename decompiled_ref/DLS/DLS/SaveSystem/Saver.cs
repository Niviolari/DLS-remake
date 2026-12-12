using DLS.Description;

namespace DLS.SaveSystem;

public static class Saver
{
	public static void SaveAppSettings(AppSettings settings)
	{
	}

	public static void SaveProjectDescription(ProjectDescription projectDescription)
	{
	}

	public static void RenameProject(string nameOld, string nameNew)
	{
	}

	public static void DuplicateProject(string nameOriginal, string nameDuplicate)
	{
	}

	public static void SaveChip(ChipDescription chipDescription, string projectName)
	{
	}

	public static ChipDescription CloneChipDescription(ChipDescription desc)
	{
		return null;
	}

	public static string CreateSerializedChipDescription(ChipDescription chipDescription)
	{
		return null;
	}

	public static void DeleteChip(string chipName, string projectName, bool backupInDeletedFolder = true)
	{
	}

	public static void DeleteProject(string projectName, bool backupInDeletedFolder = true)
	{
	}

	public static bool HasUnsavedChanges(ChipDescription lastSaved, ChipDescription current)
	{
		return false;
	}

	private static void WriteToFile(string data, string path)
	{
	}

	private static string GetChipFilePath(string chipName, string projectName)
	{
		return null;
	}
}
