using System;
using DLS.Description;
using DLS.Game;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class ChipSaveMenu
{
	private static readonly UIHandle ID_ChipNameField;

	private static readonly Func<string, bool> chipNameValidator;

	private static readonly Random rng;

	public static SubChipInstance ActiveCustomizeChip;

	private static SubChipInstance CustomizeStateBeforeEnteringCustomizeMenu;

	private static readonly string[] CancelSaveButtonNames;

	private static readonly string[] CancelRenameSaveButtonNames;

	private static readonly bool[] ButtonGroupInteractStates;

	public static ChipDescription ActiveCustomizeDescription => null;

	public static void OnMenuOpened()
	{
	}

	public static (Vector2, float) GetTextInputSize()
	{
		return default;
	}

	public static void DrawMenu()
	{
	}

	private static SubChipInstance CreateCustomizationState()
	{
		return null;
	}

	private static void OpenCustomizationMenu()
	{
	}

	public static void RevertCustomizationStateToBeforeEnteringCustomizeMenu()
	{
	}

	private static SubChipInstance CreatePreviewSubChipInstance(ChipDescription desc)
	{
		return null;
	}

	public static bool ValidateChipNameInput(string nameInput)
	{
		return false;
	}

	private static bool IsValidSaveName(string chipName)
	{
		return false;
	}

	private static void InitUIFromDescription(ChipDescription chipDesc)
	{
	}

	private static void Save(Project.SaveMode mode)
	{
	}

	private static void Cancel()
	{
	}

	private static void CloseMenu()
	{
	}

	public static void Reset()
	{
	}
}
