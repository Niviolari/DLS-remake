using System;
using Il2CppDummyDll;
using Seb.Vis.Text.FontLoading;
using UnityEngine;

namespace Seb.Vis.Text.Rendering;

[Token(Token = "0x2000026")]
public static class TextLayoutHelper
{
	[Token(Token = "0x2000027")]
	public enum ChunkType
	{
		[Token(Token = "0x40000A3")]
		Empty,
		[Token(Token = "0x40000A4")]
		Glyph,
		[Token(Token = "0x40000A5")]
		RichTextTag
	}

	[Token(Token = "0x2000028")]
	public enum RichTextTagType
	{
		[Token(Token = "0x40000A7")]
		None,
		[Token(Token = "0x40000A8")]
		ColorBlockStart,
		[Token(Token = "0x40000A9")]
		ColorBlockEnd,
		[Token(Token = "0x40000AA")]
		HalfSpace
	}

	[Token(Token = "0x2000029")]
	public struct Info
	{
		[Token(Token = "0x40000AB")]
		[FieldOffset(Offset = "0x0")]
		public Vector2 advance;

		[Token(Token = "0x40000AC")]
		[FieldOffset(Offset = "0x8")]
		public Glyph glyph;

		[Token(Token = "0x40000AD")]
		[FieldOffset(Offset = "0x10")]
		public ChunkType type;

		[Token(Token = "0x40000AE")]
		[FieldOffset(Offset = "0x14")]
		public RichTextInfo richTextInfo;
	}

	[Token(Token = "0x200002A")]
	public struct RichTextInfo
	{
		[Token(Token = "0x40000AF")]
		[FieldOffset(Offset = "0x0")]
		public RichTextTagType tagType;

		[Token(Token = "0x40000B0")]
		[FieldOffset(Offset = "0x4")]
		public int indexJump;

		[Token(Token = "0x40000B1")]
		[FieldOffset(Offset = "0x8")]
		public Color richTextCol;
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x171A90", Offset = "0x170490", VA = "0x180171A90")]
	private static float SpaceSize(FontData fontData)
	{
		return default;
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1713B0", Offset = "0x16FDB0", VA = "0x1801713B0")]
	public static Info CalculateNextAdvance(ReadOnlySpan<char> text, int index, FontData fontData, TextRenderer.LayoutSettings settings, Vector2 advance)
	{
		return default;
	}

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x171620", Offset = "0x170020", VA = "0x180171620")]
	public static RichTextInfo RichTextTagParse(ReadOnlySpan<char> text, int index)
	{
		return default;
	}
}
