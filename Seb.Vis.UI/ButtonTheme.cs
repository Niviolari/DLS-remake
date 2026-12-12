using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.UI;

[Serializable]
[Token(Token = "0x2000020")]
public struct ButtonTheme
{
	[Serializable]
	[Token(Token = "0x2000021")]
	public struct StateCols
	{
		[Token(Token = "0x400008D")]
		[FieldOffset(Offset = "0x0")]
		public Color normal;

		[Token(Token = "0x400008E")]
		[FieldOffset(Offset = "0x10")]
		public Color hover;

		[Token(Token = "0x400008F")]
		[FieldOffset(Offset = "0x20")]
		public Color pressed;

		[Token(Token = "0x4000090")]
		[FieldOffset(Offset = "0x30")]
		public Color inactive;

		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x170790", Offset = "0x16F190", VA = "0x180170790")]
		public StateCols(Color normal, Color hover, Color pressed, Color inactive)
		{
		}

		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x170750", Offset = "0x16F150", VA = "0x180170750")]
		public Color GetCol(bool isHover, bool isPressed, bool isActive)
		{
			return default;
		}
	}

	[Token(Token = "0x4000088")]
	[FieldOffset(Offset = "0x0")]
	public FontType font;

	[Token(Token = "0x4000089")]
	[FieldOffset(Offset = "0x4")]
	public float fontSize;

	[Token(Token = "0x400008A")]
	[FieldOffset(Offset = "0x8")]
	public StateCols textCols;

	[Token(Token = "0x400008B")]
	[FieldOffset(Offset = "0x48")]
	public StateCols buttonCols;

	[Token(Token = "0x400008C")]
	[FieldOffset(Offset = "0x88")]
	public Vector2 paddingScale;
}
