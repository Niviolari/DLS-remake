using System.Collections.Generic;
using Il2CppDummyDll;
using Seb.Vis.Text.FontLoading;
using UnityEngine;

namespace Seb.Vis.Text.Rendering;

[Token(Token = "0x200002B")]
public class TextRenderData
{
	[Token(Token = "0x40000B2")]
	[FieldOffset(Offset = "0x10")]
	public readonly List<Vector2> bezierPoints;

	[Token(Token = "0x40000B3")]
	[FieldOffset(Offset = "0x18")]
	public readonly List<int> glyphMetadata;

	[Token(Token = "0x40000B4")]
	[FieldOffset(Offset = "0x20")]
	public readonly Dictionary<Glyph, int> glyphMetadataIndexLookup;

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x171AE0", Offset = "0x1704E0", VA = "0x180171AE0")]
	public TextRenderData()
	{
	}
}
