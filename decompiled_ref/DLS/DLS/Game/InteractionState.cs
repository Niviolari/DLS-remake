namespace DLS.Game;

public static class InteractionState
{
	private class UnspecifiedInteractableElement : IInteractable
	{
	}

	public static bool MouseIsOverUI;

	private static readonly IInteractable unspecifiedElement;

	public static IInteractable ElementUnderMouse { get; private set; }

	public static IInteractable ElementUnderMousePrevFrame { get; private set; }

	public static PinInstance PinUnderMouse => null;

	public static void NotifyElementUnderMouse(IInteractable element)
	{
	}

	public static void NotifyUnspecifiedElementUnderMouse()
	{
	}

	public static void ClearFrame()
	{
	}

	public static void Reset()
	{
	}
}
