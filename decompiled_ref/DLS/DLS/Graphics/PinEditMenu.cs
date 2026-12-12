using DLS.Game;
using Seb.Vis.UI;

namespace DLS.Graphics;

public static class PinEditMenu
{
	private static DevPinInstance devPin;

	private static readonly UIHandle ID_NameField;

	private static readonly UIHandle ID_ValueDisplayMode;

	private static readonly string[] CancelConfirmButtonNames;

	private static readonly bool[] ButtonGroupInteractStates;

	private static readonly string[] PinDecimalDisplayOptions;

	public static void OnMenuOpened()
	{
	}

	public static void DrawMenu()
	{
	}

	private static void Confirm(string newName)
	{
	}

	private static void Cancel()
	{
	}

	public static void SetTargetPin(DevPinInstance devPin)
	{
	}

	private static bool ValidatePinNameInput(string name)
	{
		return false;
	}
}
