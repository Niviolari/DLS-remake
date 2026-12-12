using Il2CppDummyDll;
using Seb.Vis.Text.FontLoading;
using UnityEngine;

namespace Seb.Vis.Internal;

[Token(Token = "0x200004C")]
public readonly struct TextDrawData
{
	[Token(Token = "0x4000152")]
	[FieldOffset(Offset = "0x0")]
	public readonly FontData fontData;

	[Token(Token = "0x4000153")]
	[FieldOffset(Offset = "0x8")]
	public readonly string text;

	[Token(Token = "0x4000154")]
	[FieldOffset(Offset = "0x10")]
	public readonly char[] charArray;

	[Token(Token = "0x4000155")]
	[FieldOffset(Offset = "0x18")]
	public readonly bool useCharArray;

	[Token(Token = "0x4000156")]
	[FieldOffset(Offset = "0x1C")]
	public readonly int textLength;

	[Token(Token = "0x4000157")]
	[FieldOffset(Offset = "0x20")]
	public readonly float fontSize;

	[Token(Token = "0x4000158")]
	[FieldOffset(Offset = "0x24")]
	public readonly float lineSpacing;

	[Token(Token = "0x4000159")]
	[FieldOffset(Offset = "0x28")]
	public readonly Vector2 pos;

	[Token(Token = "0x400015A")]
	[FieldOffset(Offset = "0x30")]
	public readonly Anchor anchor;

	[Token(Token = "0x400015B")]
	[FieldOffset(Offset = "0x34")]
	public readonly Color col;

	[Token(Token = "0x400015C")]
	[FieldOffset(Offset = "0x44")]
	public readonly Vector2 maskMin;

	[Token(Token = "0x400015D")]
	[FieldOffset(Offset = "0x4C")]
	public readonly Vector2 maskMax;

	[Token(Token = "0x600015B")]
	[Address(RVA = "0x183AE0", Offset = "0x1824E0", VA = "0x180183AE0")]
	public TextDrawData(FontData fontData, string text, float fontSize, float lineSpacing, Vector2 pos, Anchor anchor, Color col, Vector2 maskMin, Vector2 maskMax)
	{
	}

	[Token(Token = "0x600015C")]
	[Address(RVA = "0x183B60", Offset = "0x182560", VA = "0x180183B60")]
	public TextDrawData(FontData fontData, char[] text, int textLength, float fontSize, float lineSpacing, Vector2 pos, Anchor anchor, Color col, Vector2 maskMin, Vector2 maskMax)
	{
	}
}
