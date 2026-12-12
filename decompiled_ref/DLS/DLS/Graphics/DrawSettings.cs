using Seb.Vis;
using Seb.Vis.UI;
using UnityEngine;

namespace DLS.Graphics;

public static class DrawSettings
{
	public class ThemeDLS
	{
		public Color BackgroundCol;

		public Color DevPinHandle;

		public Color DevPinHandleHighlighted;

		public Color GridCol;

		public Color PinCol;

		public Color PinHighlightCol;

		public Color PinInvalidCol;

		public Color PinLabelCol;

		public Color SelectionBoxCol;

		public Color SelectionBoxInvalidCol;

		public Color SelectionBoxMovingCol;

		public Color SelectionBoxOtherIsInvaldCol;

		public Color[] SevenSegCols;

		public Color StateDisconnectedCol;

		public Color[] StateHighCol;

		public Color[] StateHoverCol;

		public Color[] StateLowCol;
	}

	public class UIThemeDLS
	{
		public ButtonTheme ButtonTheme;

		public CheckboxTheme CheckBoxTheme;

		public ButtonTheme ChipButton;

		public ButtonTheme ChipLibraryChipToggleOff;

		public ButtonTheme ChipLibraryChipToggleOn;

		public ButtonTheme ChipLibraryCollectionToggleOff;

		public ButtonTheme ChipLibraryCollectionToggleOn;

		public InputFieldTheme ChipNameInputField;

		public FontType FontBold;

		public FontType FontRegular;

		public float FontSizeRegular;

		public Color InfoBarCol;

		public ButtonTheme MainMenuButtonTheme;

		public Color MenuBackgroundOverlayCol;

		public ButtonTheme MenuButtonTheme;

		public Color MenuPanelCol;

		public ButtonTheme MenuPopupButtonTheme;

		public WheelSelectorTheme OptionsWheel;

		public ButtonTheme ProjectSelectionButton;

		public ButtonTheme ProjectSelectionButtonSelected;

		public ScrollViewTheme ScrollTheme;

		public Color StarredBarCol;
	}

	public static readonly Vector2 LabelBackgroundPadding;

	public static readonly ThemeDLS ActiveTheme;

	public static readonly UIThemeDLS ActiveUITheme;

	public static Color GetStateColour(bool isHigh, uint index, bool hover = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static ThemeDLS CreateTheme()
	{
		return null;
	}

	private static UIThemeDLS CreateUITheme()
	{
		return null;
	}
}
