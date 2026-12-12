using System.Collections.Generic;
using Il2CppDummyDll;
using Seb.Types;
using Seb.Vis.Internal;
using Seb.Vis.Text.Rendering;
using UnityEngine.Rendering;

namespace Seb.Vis;

[Token(Token = "0x200000B")]
public class TextDrawManager : Drawer<TextDrawData>
{
	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x0")]
	private static readonly TextRenderData sharedTextRenderData;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x38")]
	private readonly Queue<TextRenderer> textLayerRenderers;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x40")]
	private readonly Pool<TextRenderer> textRendererPool;

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x170980", Offset = "0x16F380", VA = "0x180170980")]
	private static TextRenderer CreateNewTextRenderer()
	{
		return null;
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x170E80", Offset = "0x16F880", VA = "0x180170E80", Slot = "5")]
	protected override void InitFrame()
	{
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x170AA0", Offset = "0x16F4A0", VA = "0x180170AA0", Slot = "4")]
	protected override void DrawLayer(CommandBuffer cmd, int startIndex, int count, Draw.LayerInfo layerInfo)
	{
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x170EF0", Offset = "0x16F8F0", VA = "0x180170EF0", Slot = "6")]
	protected override void OnLayerAdded(Draw.LayerInfo layerInfo)
	{
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1711C0", Offset = "0x16FBC0", VA = "0x1801711C0", Slot = "7")]
	public override void Release()
	{
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x170FA0", Offset = "0x16F9A0", VA = "0x180170FA0")]
	private void ReleaseUnusedTextRenderers()
	{
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x171290", Offset = "0x16FC90", VA = "0x180171290")]
	public TextDrawManager()
	{
	}
}
