using System.Collections.Generic;
using Il2CppDummyDll;

namespace Seb.Vis.Text.FontLoading;

[Token(Token = "0x2000035")]
public static class FontParser
{
	[Token(Token = "0x2000036")]
	public readonly struct GlyphMap
	{
		[Token(Token = "0x40000E4")]
		[FieldOffset(Offset = "0x0")]
		public readonly uint GlyphIndex;

		[Token(Token = "0x40000E5")]
		[FieldOffset(Offset = "0x4")]
		public readonly uint Unicode;

		[Token(Token = "0x6000118")]
		[Address(RVA = "0x16EE80", Offset = "0x16D880", VA = "0x18016EE80")]
		public GlyphMap(uint index, uint unicode)
		{
		}
	}

	[Token(Token = "0x2000037")]
	public class GlyphRaw
	{
		[Token(Token = "0x40000E6")]
		[FieldOffset(Offset = "0x10")]
		public int AdvanceWidth;

		[Token(Token = "0x40000E7")]
		[FieldOffset(Offset = "0x18")]
		public int[] ContourEndIndices;

		[Token(Token = "0x40000E8")]
		[FieldOffset(Offset = "0x20")]
		public uint GlyphIndex;

		[Token(Token = "0x40000E9")]
		[FieldOffset(Offset = "0x24")]
		public int LeftSideBearing;

		[Token(Token = "0x40000EA")]
		[FieldOffset(Offset = "0x28")]
		public int MaxX;

		[Token(Token = "0x40000EB")]
		[FieldOffset(Offset = "0x2C")]
		public int MaxY;

		[Token(Token = "0x40000EC")]
		[FieldOffset(Offset = "0x30")]
		public int MinX;

		[Token(Token = "0x40000ED")]
		[FieldOffset(Offset = "0x34")]
		public int MinY;

		[Token(Token = "0x40000EE")]
		[FieldOffset(Offset = "0x38")]
		public Point[] Points;

		[Token(Token = "0x40000EF")]
		[FieldOffset(Offset = "0x40")]
		public uint UnicodeValue;

		[Token(Token = "0x6000119")]
		[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
		public GlyphRaw()
		{
		}
	}

	[Token(Token = "0x2000038")]
	public struct Point
	{
		[Token(Token = "0x40000F0")]
		[FieldOffset(Offset = "0x0")]
		public int X;

		[Token(Token = "0x40000F1")]
		[FieldOffset(Offset = "0x4")]
		public int Y;

		[Token(Token = "0x40000F2")]
		[FieldOffset(Offset = "0x8")]
		public bool OnCurve;
	}

	[Token(Token = "0x2000039")]
	public readonly struct TableMap
	{
		[Token(Token = "0x40000F3")]
		[FieldOffset(Offset = "0x0")]
		public readonly uint Cmap;

		[Token(Token = "0x40000F4")]
		[FieldOffset(Offset = "0x4")]
		public readonly uint Head;

		[Token(Token = "0x40000F5")]
		[FieldOffset(Offset = "0x8")]
		public readonly uint Maxp;

		[Token(Token = "0x40000F6")]
		[FieldOffset(Offset = "0xC")]
		public readonly uint Hhea;

		[Token(Token = "0x40000F7")]
		[FieldOffset(Offset = "0x10")]
		public readonly uint Hmtx;

		[Token(Token = "0x40000F8")]
		[FieldOffset(Offset = "0x14")]
		public readonly uint Loca;

		[Token(Token = "0x40000F9")]
		[FieldOffset(Offset = "0x18")]
		public readonly uint Glyf;

		[Token(Token = "0x40000FA")]
		[FieldOffset(Offset = "0x1C")]
		public readonly uint Post;

		[Token(Token = "0x600011A")]
		[Address(RVA = "0x1707C0", Offset = "0x16F1C0", VA = "0x1801707C0")]
		public TableMap(Dictionary<string, uint> map)
		{
		}
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x16C420", Offset = "0x16AE20", VA = "0x18016C420")]
	public static FontData Parse(byte[] bytes)
	{
		return null;
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x16C5A0", Offset = "0x16AFA0", VA = "0x18016C5A0")]
	private static FontData Parse(FontReader reader)
	{
		return null;
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x16B430", Offset = "0x169E30", VA = "0x18016B430")]
	private static bool CheckIfMonospaced(FontReader reader, TableMap tableMap)
	{
		return default;
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x16B6D0", Offset = "0x16A0D0", VA = "0x18016B6D0")]
	private static int GetBytesPerLocationEntry(FontReader reader, TableMap tableMap)
	{
		return default;
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x16C390", Offset = "0x16AD90", VA = "0x18016C390")]
	private static int GetUnitsPerEm(FontReader reader, TableMap tableMap)
	{
		return default;
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x16B780", Offset = "0x16A180", VA = "0x18016B780")]
	private static int GetGlyphCount(FontReader reader, TableMap tableMap)
	{
		return default;
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x16B020", Offset = "0x169A20", VA = "0x18016B020")]
	private static void ApplyLayoutInfo(FontReader reader, TableMap tableMap, GlyphRaw[] glyphs, int numGlyphs)
	{
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x16D980", Offset = "0x16C380", VA = "0x18016D980")]
	private static TableMap ReadTableLocations(FontReader reader)
	{
		return default;
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x16C890", Offset = "0x16B290", VA = "0x18016C890")]
	private static GlyphRaw[] ReadAllGlyphs(FontReader reader, TableMap tableMap, int numGlyphs)
	{
		return null;
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x16CE40", Offset = "0x16B840", VA = "0x18016CE40")]
	private static GlyphRaw ReadGlyph(FontReader reader, uint[] glyphLocations, uint glyphIndex)
	{
		return null;
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x16D500", Offset = "0x16BF00", VA = "0x18016D500")]
	private static GlyphRaw ReadSimpleGlyph(FontReader reader, uint[] glyphLocations, uint glyphIndex)
	{
		return null;
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x16CA70", Offset = "0x16B470", VA = "0x18016CA70")]
	private static GlyphRaw ReadCompoundGlyph(FontReader reader, uint[] glyphLocations, uint glyphIndex)
	{
		return null;
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x16CF20", Offset = "0x16B920", VA = "0x18016CF20")]
	private static (GlyphRaw, bool) ReadNextComponentGlyph(FontReader reader, uint[] glyphLocations, uint glyphLocation)
	{
		return default;
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x16B4E0", Offset = "0x169EE0", VA = "0x18016B4E0")]
	private static uint[] GetAllGlyphLocations(FontReader reader, int numGlyphs, TableMap tableMap)
	{
		return null;
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x16B860", Offset = "0x16A260", VA = "0x18016B860")]
	private static GlyphMap[] GetUnicodeToGlyphIndexMappings(FontReader reader, uint cmapOffset)
	{
		return null;
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x16B4D0", Offset = "0x169ED0", VA = "0x18016B4D0")]
	private static bool FlagBitIsSet(byte flag, int bitIndex)
	{
		return default;
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x16B4C0", Offset = "0x169EC0", VA = "0x18016B4C0")]
	private static bool FlagBitIsSet(uint flag, int bitIndex)
	{
		return default;
	}
}
