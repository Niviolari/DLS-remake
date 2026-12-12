using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.UI;

[Token(Token = "0x200001F")]
public struct WheelSelectorTheme
{
	[Token(Token = "0x4000084")]
	[FieldOffset(Offset = "0x0")]
	public ButtonTheme buttonTheme;

	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x90")]
	public Color backgroundCol;

	[Token(Token = "0x4000086")]
	[FieldOffset(Offset = "0xA0")]
	public Color textCol;

	[Token(Token = "0x4000087")]
	[FieldOffset(Offset = "0xB0")]
	public Color inactiveTextCol;
}
