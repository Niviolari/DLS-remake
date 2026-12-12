using System;
using DLS.Description;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class MainMenu
{
	private enum MenuScreen
	{
		Main,
		LoadProject,
		Settings,
		About
	}

	private enum PopupKind
	{
		None,
		DeleteConfirmation,
		NamePopup_RenameProject,
		NamePopup_DuplicateProject,
		NamePopup_NewProject
	}

	private static MenuScreen activeMenuScreen;

	private static PopupKind activePopup;

	private static AppSettings EditedAppSettings;

	private static readonly UIHandle ID_ProjectNameInput;

	private static readonly UIHandle ID_DisplayResolutionWheel;

	private static readonly UIHandle ID_FullscreenWheel;

	private static readonly UIHandle ID_ProjectsScrollView;

	private static readonly string[] SettingsWheelFullScreenOptions;

	private static readonly FullScreenMode[] FullScreenModes;

	private static readonly string[] SettingsWheelVSyncOptions;

	private static readonly Func<string, bool> projectNameValidator;

	private static readonly UI.ScrollViewDrawContentFunc loadProjectScrollViewDrawer;

	private static readonly string[] menuButtonNames;

	private static readonly string[] openProjectButtonNames;

	private static readonly Vector2Int[] Resolutions;

	private static readonly string[] ResolutionNames;

	private static readonly string[] FullScreenResName;

	private static readonly string[] settingsButtonGroupNames;

	private static readonly bool[] settingsButtonGroupStates;

	private static readonly bool[] openProjectButtonStates;

	private static ProjectDescription[] allProjectDescriptions;

	private static string[] allProjectNames;

	private static (bool compatible, string message)[] projectCompatibilities;

	private static int selectedProjectIndex;

	private static readonly string authorString;

	private static readonly string versionString;

	private static string SelectedProjectName => null;

	private static string FormatButtonString(string s)
	{
		return null;
	}

	public static void Draw()
	{
	}

	public static void OnMenuOpened()
	{
	}

	private static void DrawMainScreen()
	{
	}

	private static void DrawLoadProjectScreen()
	{
	}

	private static bool ProjectNameValidator(string inputString)
	{
		return false;
	}

	private static void DrawAllProjectsInScrollView(Vector2 topLeft, float width, bool isLayoutPass)
	{
	}

	private static void RefreshLoadedProjects()
	{
	}

	private static (bool, string) CanOpenProject(ProjectDescription projectDescription)
	{
		return default;
	}

	private static void BackToMain()
	{
	}

	private static void OnSettingsMenuOpened()
	{
	}

	private static void DrawSettingsScreen()
	{
	}

	private static void DrawNamePopup()
	{
	}

	private static void OnNamePopupConfirmed(PopupKind kind, string name)
	{
	}

	private static void DrawDeleteProjectConfirmationPopup()
	{
	}

	private static void DrawAboutScreen()
	{
	}

	private static void DrawVersionInfo()
	{
	}

	private static string ResolutionToString(Vector2Int r)
	{
		return null;
	}

	private static void Quit()
	{
	}
}
