using System;
using DLS.Description;
using DLS.Game;
using Seb.Helpers;
using Seb.Vis;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics
{
	public static class DisplayEditMenu
	{
		static SubChipInstance displayChip;
		static int width;
		static int height;

		static readonly UIHandle ID_WidthInput = new("XYDisplay_Width");
		static readonly UIHandle ID_HeightInput = new("XYDisplay_Height");
		static readonly Func<string, bool> sizeInputValidator = ValidateSizeInput;

		public static void DrawMenu()
		{
			MenuHelper.DrawBackgroundOverlay();
			Draw.ID panelID = UI.ReservePanel();
			DrawSettings.UIThemeDLS theme = DrawSettings.ActiveUITheme;

			Vector2 pos = UI.Centre + Vector2.up * (UI.HalfHeight * 0.25f);

			using (UI.BeginBoundsScope(true))
			{
				UI.DrawText("Display size", theme.FontBold, theme.FontSizeRegular, pos, Anchor.TextCentre, Color.white * 0.8f);

				InputFieldTheme inputFieldTheme = theme.ChipNameInputField;
				inputFieldTheme.fontSize = theme.FontSizeRegular;

				Vector2 size = new(5.6f, DrawSettings.SelectorWheelHeight);
				Vector2 widthInputPos = UI.PrevBounds.CentreBottom + Vector2.down * DrawSettings.VerticalButtonSpacing;
				Vector2 heightInputPos = widthInputPos + Vector2.down * (size.y + DrawSettings.VerticalButtonSpacing);

				Vector2 labelOffset = Vector2.left * (size.x / 2 + 0.6f) + Vector2.down * (size.y / 2);
				UI.DrawText("Width", theme.FontBold, theme.FontSizeRegular, widthInputPos + labelOffset, Anchor.TextCentreRight, Color.white * 0.8f);
				UI.DrawText("Height", theme.FontBold, theme.FontSizeRegular, heightInputPos + labelOffset, Anchor.TextCentreRight, Color.white * 0.8f);

				InputFieldState widthState = UI.InputField(ID_WidthInput, inputFieldTheme, widthInputPos, size, string.Empty, Anchor.CentreTop, 1, sizeInputValidator, forceFocus: true);
				int.TryParse(widthState.text, out width);

				InputFieldState heightState = UI.InputField(ID_HeightInput, inputFieldTheme, heightInputPos, size, string.Empty, Anchor.CentreTop, 1, sizeInputValidator);
				int.TryParse(heightState.text, out height);

				MenuHelper.CancelConfirmResult result = MenuHelper.DrawCancelConfirmButtons(UI.GetCurrentBoundsScope().BottomLeft, UI.GetCurrentBoundsScope().Width, true);
				MenuHelper.DrawReservedMenuPanel(panelID, UI.GetCurrentBoundsScope());

				if (result == MenuHelper.CancelConfirmResult.Cancel)
				{
					UIDrawer.SetActiveMenu(UIDrawer.MenuType.None);
				}
				else if (result == MenuHelper.CancelConfirmResult.Confirm)
				{
					width = Mathf.Clamp(width, XYDisplayHelper.MinSize, XYDisplayHelper.MaxSize);
					height = Mathf.Clamp(height, XYDisplayHelper.MinSize, XYDisplayHelper.MaxSize);

					displayChip.ApplyXYDisplaySize(width, height);
					Project.ActiveProject.NotifySubChipStructureChanged();
					UIDrawer.SetActiveMenu(UIDrawer.MenuType.None);
				}
			}
		}

		public static void OnMenuOpened()
		{
			displayChip = (SubChipInstance)ContextMenu.interactionContext;
			(width, height) = XYDisplayHelper.ReadSize(displayChip.InternalData);
			UI.GetInputFieldState(ID_WidthInput).SetText(width.ToString());
			UI.GetInputFieldState(ID_HeightInput).SetText(height.ToString());
		}

		static bool ValidateSizeInput(string s)
		{
			if (s.Length > 4) return false;
			if (string.IsNullOrEmpty(s)) return true;
			if (s.Contains(" ")) return false;
			return int.TryParse(s, out _);
		}
	}
}
