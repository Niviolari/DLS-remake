using Il2CppDummyDll;

namespace Seb.Vis.UI;

[Token(Token = "0x200001C")]
public class UIThemeCLASS
{
	[Token(Token = "0x4000075")]
	[FieldOffset(Offset = "0x10")]
	public readonly UIThemeLibrary.ThemeName ThemeName;

	[Token(Token = "0x4000076")]
	[FieldOffset(Offset = "0x14")]
	public ButtonTheme buttonTheme;

	[Token(Token = "0x4000077")]
	[FieldOffset(Offset = "0xA4")]
	public CheckboxTheme checkboxTheme;

	[Token(Token = "0x4000078")]
	[FieldOffset(Offset = "0xC4")]
	public InputFieldTheme inputFieldTheme;

	[Token(Token = "0x4000079")]
	[FieldOffset(Offset = "0x10C")]
	public WheelSelectorTheme wheelSelector;

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x1739B0", Offset = "0x1723B0", VA = "0x1801739B0")]
	public UIThemeCLASS(UIThemeLibrary.ThemeName themeName)
	{
	}
}
