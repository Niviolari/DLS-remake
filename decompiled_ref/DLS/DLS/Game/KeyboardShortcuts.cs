using UnityEngine;

namespace DLS.Game;

public static class KeyboardShortcuts
{
	public static bool MainMenu_NewProjectShortcutTriggered => false;

	public static bool MainMenu_OpenProjectShortcutTriggered => false;

	public static bool MainMenu_SettingsShortcutTriggered => false;

	public static bool MainMenu_QuitShortcutTriggered => false;

	public static bool SaveShortcutTriggered => false;

	public static bool LibraryShortcutTriggered => false;

	public static bool PreferencesShortcutTriggered => false;

	public static bool CreateNewChipShortcutTriggered => false;

	public static bool QuitToMainMenuShortcutTriggered => false;

	public static bool SearchShortcutTriggered => false;

	public static bool DuplicateShortcutTriggered => false;

	public static bool ToggleGridShortcutTriggered => false;

	public static bool ResetCameraShortcutTriggered => false;

	public static bool UndoShortcutTriggered => false;

	public static bool RedoShortcutTriggered => false;

	public static bool CancelShortcutTriggered => false;

	public static bool ConfirmShortcutTriggered => false;

	public static bool DeleteShortcutTriggered => false;

	public static bool SimNextStepShortcutTriggered => false;

	public static bool SimPauseToggleShortcutTriggered => false;

	public static bool OpenSaveDataFolderShortcutTriggered => false;

	public static bool SnapModeHeld => false;

	public static bool MultiModeHeld => false;

	public static bool StraightLineModeHeld => false;

	public static bool CameraActionKeyHeld => false;

	public static bool TakeFirstFromCollectionModifierHeld => false;

	private static bool CtrlShortcutTriggered(KeyCode key)
	{
		return false;
	}

	private static bool CtrlShiftShortcutTriggered(KeyCode key)
	{
		return false;
	}
}
