using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.UI;

[Serializable]
[Token(Token = "0x2000022")]
public struct InputFieldTheme
{
	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x0")]
	public FontType font;

	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x4")]
	public float fontSize;

	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x8")]
	public Color defaultTextCol;

	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x18")]
	public Color textCol;

	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x28")]
	public Color bgCol;

	[Token(Token = "0x4000096")]
	[FieldOffset(Offset = "0x38")]
	public Color focusBorderCol;
}
