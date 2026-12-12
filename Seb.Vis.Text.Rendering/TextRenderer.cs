using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Seb.Vis.Text.FontLoading;
using UnityEngine;
using UnityEngine.Rendering;

namespace Seb.Vis.Text.Rendering;

[Token(Token = "0x200002C")]
public class TextRenderer
{
	[Token(Token = "0x200002D")]
	public readonly struct InstanceData
	{
		[Token(Token = "0x40000C6")]
		[FieldOffset(Offset = "0x0")]
		public readonly Vector2 pos;

		[Token(Token = "0x40000C7")]
		[FieldOffset(Offset = "0x8")]
		public readonly Vector2 sizeEm;

		[Token(Token = "0x40000C8")]
		[FieldOffset(Offset = "0x10")]
		public readonly Color col;

		[Token(Token = "0x40000C9")]
		[FieldOffset(Offset = "0x20")]
		public readonly float fontSize;

		[Token(Token = "0x40000CA")]
		[FieldOffset(Offset = "0x24")]
		public readonly int dataOffset;

		[Token(Token = "0x40000CB")]
		[FieldOffset(Offset = "0x28")]
		public readonly int groupIndex;

		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x16F9D0", Offset = "0x16E3D0", VA = "0x18016F9D0")]
		public InstanceData(Vector2 pos, Vector2 sizeEm, Color col, float fontSize, int dataOffset, int groupIndex)
		{
		}
	}

	[Token(Token = "0x200002E")]
	public readonly struct TextGroup
	{
		[Token(Token = "0x40000CC")]
		[FieldOffset(Offset = "0x0")]
		public readonly Vector2 Offset;

		[Token(Token = "0x40000CD")]
		[FieldOffset(Offset = "0x8")]
		public readonly Vector2 MaskMin;

		[Token(Token = "0x40000CE")]
		[FieldOffset(Offset = "0x10")]
		public readonly Vector2 MaskMax;

		[Token(Token = "0x40000CF")]
		[FieldOffset(Offset = "0x18")]
		public readonly int UseScreenSpace;

		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x171390", Offset = "0x16FD90", VA = "0x180171390")]
		public TextGroup(Vector2 offset, Vector2 maskMin, Vector2 maskMax, int useScreenSpace)
		{
		}
	}

	[Token(Token = "0x200002F")]
	public readonly struct BoundingBox
	{
		[Token(Token = "0x40000D0")]
		[FieldOffset(Offset = "0x0")]
		public readonly Vector2 BoundsMin;

		[Token(Token = "0x40000D1")]
		[FieldOffset(Offset = "0x8")]
		public readonly Vector2 BoundsMax;

		[Token(Token = "0x17000026")]
		public Vector2 Centre
		{
			[Token(Token = "0x60000F6")]
			[Address(RVA = "0x1643D0", Offset = "0x162DD0", VA = "0x1801643D0")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000027")]
		public Vector2 Size
		{
			[Token(Token = "0x60000F7")]
			[Address(RVA = "0x164400", Offset = "0x162E00", VA = "0x180164400")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x1643C0", Offset = "0x162DC0", VA = "0x1801643C0")]
		public BoundingBox(Vector2 boundsMin, Vector2 boundsMax)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000030")]
	public struct LayoutSettings : IEquatable<LayoutSettings>
	{
		[Token(Token = "0x40000D2")]
		[FieldOffset(Offset = "0x0")]
		public float FontSize;

		[Token(Token = "0x40000D3")]
		[FieldOffset(Offset = "0x4")]
		public float LineSpacing;

		[Token(Token = "0x40000D4")]
		[FieldOffset(Offset = "0x8")]
		public float LetterSpacing;

		[Token(Token = "0x40000D5")]
		[FieldOffset(Offset = "0xC")]
		public float WordSpacing;

		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x16FA50", Offset = "0x16E450", VA = "0x18016FA50")]
		public LayoutSettings(float fontSize, float lineSpacing, float letterSpacing, float wordSpacing)
		{
		}

		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x16FA10", Offset = "0x16E410", VA = "0x18016FA10", Slot = "4")]
		public bool Equals(LayoutSettings other)
		{
			return default;
		}
	}

	[Token(Token = "0x40000B5")]
	private const string ShaderFileName = "TextShader";

	[Token(Token = "0x40000B6")]
	[FieldOffset(Offset = "0x0")]
	private static readonly int id_bezierBuffer;

	[Token(Token = "0x40000B7")]
	[FieldOffset(Offset = "0x4")]
	private static readonly int id_metadataBuffer;

	[Token(Token = "0x40000B8")]
	[FieldOffset(Offset = "0x8")]
	private static readonly int id_instanceDataBuffer;

	[Token(Token = "0x40000B9")]
	[FieldOffset(Offset = "0xC")]
	private static readonly int id_textGroupBuffer;

	[Token(Token = "0x40000BA")]
	[FieldOffset(Offset = "0x10")]
	private readonly List<InstanceData> perGlyphInstanceData;

	[Token(Token = "0x40000BB")]
	[FieldOffset(Offset = "0x18")]
	private readonly List<TextGroup> textGroups;

	[Token(Token = "0x40000BC")]
	[FieldOffset(Offset = "0x20")]
	private readonly TextRenderData textRenderData;

	[Token(Token = "0x40000BD")]
	[FieldOffset(Offset = "0x28")]
	private ComputeBuffer argsBuffer;

	[Token(Token = "0x40000BE")]
	[FieldOffset(Offset = "0x30")]
	private ComputeBuffer bezierBuffer;

	[Token(Token = "0x40000BF")]
	[FieldOffset(Offset = "0x38")]
	private (Vector2 min, Vector2 max) bounds;

	[Token(Token = "0x40000C0")]
	[FieldOffset(Offset = "0x48")]
	private Material fontMat;

	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x50")]
	private ComputeBuffer instanceDataBuffer;

	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x58")]
	private int lastInitFrame;

	[Token(Token = "0x40000C3")]
	[FieldOffset(Offset = "0x60")]
	private ComputeBuffer metadataBuffer;

	[Token(Token = "0x40000C4")]
	[FieldOffset(Offset = "0x68")]
	private Mesh quadMesh;

	[Token(Token = "0x40000C5")]
	[FieldOffset(Offset = "0x70")]
	private ComputeBuffer textGroupBuffer;

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x173410", Offset = "0x171E10", VA = "0x180173410")]
	public TextRenderer(TextRenderData sharedTextRenderData)
	{
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x1734D0", Offset = "0x171ED0", VA = "0x1801734D0")]
	public TextRenderer()
	{
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x172D90", Offset = "0x171790", VA = "0x180172D90")]
	private void InitFrame()
	{
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x171BC0", Offset = "0x1705C0", VA = "0x180171BC0")]
	public void AddTextGroup(ReadOnlySpan<char> text, FontData fontData, LayoutSettings settings, Vector2 pos, Color textCol, bool useScreenspace, Vector2 maskMin, Vector2 maskMax, Anchor anchor)
	{
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x173100", Offset = "0x171B00", VA = "0x180173100")]
	public void Render(CommandBuffer cmd)
	{
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x171DE0", Offset = "0x1707E0", VA = "0x180171DE0")]
	public static BoundingBox CalculateLocalBounds(ReadOnlySpan<char> text, FontData fontData, LayoutSettings settings)
	{
		return default;
	}

	[Token(Token = "0x60000EE")]
	[Address(RVA = "0x171EF0", Offset = "0x1708F0", VA = "0x180171EF0")]
	public static BoundingBox CalculateWorldBounds(ReadOnlySpan<char> text, FontData fontData, LayoutSettings settings, Vector2 pos, Anchor anchor)
	{
		return default;
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x172100", Offset = "0x170B00", VA = "0x180172100")]
	private static Vector2 CalculateWorldOffset(BoundingBox localBounds, FontData fontData, Vector2 pos, Anchor anchor, LayoutSettings settings)
	{
		return default;
	}

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x1726A0", Offset = "0x1710A0", VA = "0x1801726A0")]
	private static BoundingBox CreateTextLayout(ReadOnlySpan<char> text, FontData fontData, LayoutSettings settings)
	{
		return default;
	}

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x172780", Offset = "0x171180", VA = "0x180172780")]
	private static BoundingBox CreateTextLayout(ReadOnlySpan<char> text, FontData fontData, LayoutSettings settings, Color textCol, bool populateInstances, List<InstanceData> instances, TextRenderData renderData, int groupIndex)
	{
		return default;
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x172F70", Offset = "0x171970", VA = "0x180172F70")]
	public void Release()
	{
	}
}
