using DLS.Description;
using UnityEngine;

namespace DLS.Game;

public static class Main
{
	public class Version
	{
		public readonly int Major;

		public readonly int Minor;

		public readonly int Patch;

		public Version(int major, int minor, int patch)
		{
		}

		public int ToInt()
		{
			return 0;
		}

		public static Version Parse(string versionString)
		{
			return null;
		}

		public static bool TryParse(string versionString, out Version version)
		{
			version = null;
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}

	public static readonly Version DLSVersion;

	public static readonly Version DLSVersion_EarliestCompatible;

	public static AppSettings ActiveAppSettings;

	public static AudioState audioState;

	public static Project ActiveProject { get; private set; }

	public static Vector2Int FullScreenResolution
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public static void Init(AudioState audioState)
	{
	}

	public static void Update()
	{
	}

	public static void SaveAndApplyAppSettings(AppSettings newSettings)
	{
	}

	public static void LoadMainMenu()
	{
	}

	public static void CreateOrLoadProject(string projectName, string startupChipName = "")
	{
	}

	private static Project CreateProject(string projectName)
	{
		return null;
	}

	public static void OpenSaveDataFolderInFileBrowser()
	{
	}

	private static Project LoadProject(string projectName)
	{
		return null;
	}

	private static void HandleGlobalInput()
	{
	}
}
