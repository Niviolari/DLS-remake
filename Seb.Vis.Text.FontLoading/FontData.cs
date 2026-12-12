using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Seb.Vis.Text.FontLoading;

[Token(Token = "0x2000033")]
public class FontData
{
	[Token(Token = "0x40000D6")]
	[FieldOffset(Offset = "0x10")]
	private readonly Dictionary<uint, Glyph> glyphLookup;

	[Token(Token = "0x40000D7")]
	[FieldOffset(Offset = "0x18")]
	public readonly bool IsMonospaced;

	[Token(Token = "0x40000D8")]
	[FieldOffset(Offset = "0x1C")]
	public readonly float MonospacedAdvanceWidth;

	[Token(Token = "0x40000D9")]
	[FieldOffset(Offset = "0x20")]
	public Glyph MissingGlyph;

	[Token(Token = "0x17000028")]
	public Glyph[] Glyphs
	{
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x16A550", Offset = "0x168F50", VA = "0x18016A550")]
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x16A2F0", Offset = "0x168CF0", VA = "0x18016A2F0")]
	public FontData(FontParser.GlyphRaw[] rawGlyphs, int unitsPerEm, bool isMono)
	{
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x16A0F0", Offset = "0x168AF0", VA = "0x18016A0F0")]
	private static Glyph CreateFromRawGlyph(FontParser.GlyphRaw raw, float emScale)
	{
		return null;
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x16A270", Offset = "0x168C70", VA = "0x18016A270")]
	public bool TryGetGlyph(uint unicode, out Glyph glyph)
	{
		return default;
	}
}
