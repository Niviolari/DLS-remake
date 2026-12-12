using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.UI;

[Token(Token = "0x2000023")]
public static class UIThemeLibrary
{
	[Token(Token = "0x2000024")]
	public enum ThemeName
	{
		[Token(Token = "0x400009C")]
		RedTest,
		[Token(Token = "0x400009D")]
		BlueTest
	}

	[Token(Token = "0x2000025")]
	private readonly struct ThemeCols
	{
		[Token(Token = "0x400009E")]
		[FieldOffset(Offset = "0x0")]
		public readonly Color Base;

		[Token(Token = "0x400009F")]
		[FieldOffset(Offset = "0x10")]
		public readonly Color AccentBright;

		[Token(Token = "0x40000A0")]
		[FieldOffset(Offset = "0x20")]
		public readonly Color AccentDark;

		[Token(Token = "0x40000A1")]
		[FieldOffset(Offset = "0x30")]
		public readonly Color Inactive;

		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x170790", Offset = "0x16F190", VA = "0x180170790")]
		public ThemeCols(Color baseCol, Color accentBright, Color accentDark, Color inactive)
		{
		}
	}

	[Token(Token = "0x4000097")]
	[FieldOffset(Offset = "0x0")]
	public static readonly Vector2 PaddingScaleButton;

	[Token(Token = "0x4000098")]
	[FieldOffset(Offset = "0x8")]
	private static readonly ThemeCols red;

	[Token(Token = "0x4000099")]
	[FieldOffset(Offset = "0x48")]
	private static readonly ThemeCols blue;

	[Token(Token = "0x400009A")]
	[FieldOffset(Offset = "0x88")]
	public static readonly ButtonTheme RedTheme_Button;

	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x173F50", Offset = "0x172950", VA = "0x180173F50")]
	public static UIThemeCLASS CreateTheme(ThemeName themeName)
	{
		return null;
	}

	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x173C00", Offset = "0x172600", VA = "0x180173C00")]
	private static UIThemeCLASS CreateRedTheme()
	{
		return null;
	}

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x1739E0", Offset = "0x1723E0", VA = "0x1801739E0")]
	private static UIThemeCLASS CreateBlueTheme()
	{
		return null;
	}

	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x173C80", Offset = "0x172680", VA = "0x180173C80")]
	private static UIThemeCLASS CreateTheme(ThemeName themeName, ThemeCols cols)
	{
		return null;
	}

	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x173B90", Offset = "0x172590", VA = "0x180173B90")]
	private static CheckboxTheme CreateCheckboxTheme(ThemeCols cols)
	{
		return default;
	}

	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x173BB0", Offset = "0x1725B0", VA = "0x180173BB0")]
	private static InputFieldTheme CreateInputFieldTheme(ThemeCols cols)
	{
		return default;
	}

	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x173A70", Offset = "0x172470", VA = "0x180173A70")]
	private static ButtonTheme CreateButtonTheme(ThemeCols cols)
	{
		return default;
	}

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x174130", Offset = "0x172B30", VA = "0x180174130")]
	private static WheelSelectorTheme CreateWheelSelectorTheme(ThemeCols cols, ButtonTheme buttonTheme)
	{
		return default;
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x1741C0", Offset = "0x172BC0", VA = "0x1801741C0")]
	private static Color MakeCol(int r, int g, int b)
	{
		return default;
	}
}
