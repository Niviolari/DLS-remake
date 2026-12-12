using System;
using Seb.Types;
using Seb.Vis;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class MenuHelper
{
	public enum CancelConfirmResult
	{
		None,
		Cancel,
		Confirm
	}

	private static readonly string[] CancelConfirmButtonNames;

	private static readonly bool[] CancelConfirmInteractableState;

	private static readonly string[] ButtonGroupNames;

	private static readonly bool[] ButtonGroupInteractableStates;

	public static DrawSettings.UIThemeDLS Theme => null;

	public static Vector2 DrawLabelSectionOfLabelInputPair(Vector2 topLeft, Vector2 size, string label, Color labelCol, bool drawBackground)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static int LabeledOptionsWheel(string label, Color labelCol, Vector2 topLeft, Vector2 size, UIHandle id, string[] wheelOptions, float wheelWidth, bool drawBackground = false)
	{
		return 0;
	}

	public static InputFieldState LabeledInputField(string label, Color labelCol, Vector2 topLeft, Vector2 size, UIHandle id, Func<string, bool> validation, float inputFieldWidth, bool drawBackground = false)
	{
		return null;
	}

	public static void DrawText(string text, Vector2 pos, Anchor anchor, Color col, bool bold = false)
	{
	}

	public static void DrawCentredTextWithBackground(string text, Vector2 pos, Vector2 size, Anchor anchor, Color col, Color bgCol, bool bold = false)
	{
	}

	public static void DrawLeftAlignTextWithBackground(string text, Vector2 pos, Vector2 size, Anchor anchor, Color col, Color bgCol, bool bold = false, float textPadX = 1f)
	{
	}

	public static void DrawBackgroundOverlay()
	{
	}

	public static void DrawReservedMenuPanel(Draw.ID panelID, Bounds2D contentBounds, bool pad = true)
	{
	}

	public static int DrawButtonPair(string nameA, string nameB, Vector2 topLeft, float width, bool addVerticalPadding, bool interactableA = true, bool interactableB = true, bool ignoreInputs = false)
	{
		return 0;
	}

	public static int DrawButtonTriplet(string nameA, string nameB, string nameC, Vector2 topLeft, float width, bool addVerticalPadding, bool interactableA = true, bool interactableB = true, bool interactableC = true, bool ignoreInputs = false)
	{
		return 0;
	}

	public static CancelConfirmResult DrawCancelConfirmButtons(Vector2 topLeft, float width, bool addVerticalPadding, bool useKeyboardShortcuts = true, bool canCancel = true, bool canConfirm = true)
	{
		return CancelConfirmResult.None;
	}
}
