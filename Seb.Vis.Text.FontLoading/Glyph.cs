using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.Text.FontLoading;

[Token(Token = "0x2000034")]
public class Glyph
{
	[Token(Token = "0x40000DB")]
	[FieldOffset(Offset = "0x10")]
	public float AdvanceWidth;

	[Token(Token = "0x40000DC")]
	[FieldOffset(Offset = "0x14")]
	public Vector2 BottomLeft;

	[Token(Token = "0x40000DD")]
	[FieldOffset(Offset = "0x1C")]
	public Vector2 Centre;

	[Token(Token = "0x40000DE")]
	[FieldOffset(Offset = "0x28")]
	public Vector2[][] Contours;

	[Token(Token = "0x40000DF")]
	[FieldOffset(Offset = "0x30")]
	public uint GlyphIndex;

	[Token(Token = "0x40000E0")]
	[FieldOffset(Offset = "0x34")]
	public float LeftSideBearing;

	[Token(Token = "0x40000E1")]
	[FieldOffset(Offset = "0x38")]
	public Vector2 Size;

	[Token(Token = "0x40000E2")]
	[FieldOffset(Offset = "0x40")]
	public Vector2 TopRight;

	[Token(Token = "0x40000E3")]
	[FieldOffset(Offset = "0x48")]
	public uint UnicodeValue;

	[Token(Token = "0x17000029")]
	public int NumContours
	{
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x16EE90", Offset = "0x16D890", VA = "0x18016EE90")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
	public Glyph()
	{
	}
}
