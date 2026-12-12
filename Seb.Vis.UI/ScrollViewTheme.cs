using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.UI;

[Token(Token = "0x200001D")]
public struct ScrollViewTheme
{
	[Token(Token = "0x400007A")]
	[FieldOffset(Offset = "0x0")]
	public Color backgroundCol;

	[Token(Token = "0x400007B")]
	[FieldOffset(Offset = "0x10")]
	public Color scrollBarColBackground;

	[Token(Token = "0x400007C")]
	[FieldOffset(Offset = "0x20")]
	public Color scrollBarColInactive;

	[Token(Token = "0x400007D")]
	[FieldOffset(Offset = "0x30")]
	public Color scrollBarColNormal;

	[Token(Token = "0x400007E")]
	[FieldOffset(Offset = "0x40")]
	public Color scrollBarColHover;

	[Token(Token = "0x400007F")]
	[FieldOffset(Offset = "0x50")]
	public Color scrollBarColPressed;

	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0x60")]
	public float padding;

	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x64")]
	public float scrollBarWidth;
}
