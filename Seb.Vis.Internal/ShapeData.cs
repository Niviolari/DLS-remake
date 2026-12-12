using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.Internal;

[Token(Token = "0x200004B")]
public struct ShapeData
{
	[Token(Token = "0x400014B")]
	[FieldOffset(Offset = "0x0")]
	public readonly int type;

	[Token(Token = "0x400014C")]
	[FieldOffset(Offset = "0x4")]
	public readonly Vector2 a;

	[Token(Token = "0x400014D")]
	[FieldOffset(Offset = "0xC")]
	public readonly Vector2 b;

	[Token(Token = "0x400014E")]
	[FieldOffset(Offset = "0x14")]
	public readonly float c;

	[Token(Token = "0x400014F")]
	[FieldOffset(Offset = "0x18")]
	public Color col;

	[Token(Token = "0x4000150")]
	[FieldOffset(Offset = "0x28")]
	public readonly Vector2 maskMin;

	[Token(Token = "0x4000151")]
	[FieldOffset(Offset = "0x30")]
	public readonly Vector2 maskMax;

	[Token(Token = "0x6000151")]
	[Address(RVA = "0x170680", Offset = "0x16F080", VA = "0x180170680")]
	public ShapeData(ShapeType type, Vector2 a, Vector2 b, float c, Color col)
	{
	}

	[Token(Token = "0x6000152")]
	[Address(RVA = "0x170640", Offset = "0x16F040", VA = "0x180170640")]
	public ShapeData(ShapeType type, Vector2 a, Vector2 b, float c, Color col, Vector2 maskMin, Vector2 maskMax)
	{
	}

	[Token(Token = "0x6000153")]
	[Address(RVA = "0x1703A0", Offset = "0x16EDA0", VA = "0x1801703A0")]
	public static ShapeData CreateLine(Vector2 a, Vector2 b, float thickness, Color col, Vector2 maskMin, Vector2 maskMax)
	{
		return default;
	}

	[Token(Token = "0x6000154")]
	[Address(RVA = "0x1703E0", Offset = "0x16EDE0", VA = "0x1801703E0")]
	public static ShapeData CreatePoint(Vector2 centre, Vector2 size, Color col, Vector2 maskMin, Vector2 maskMax)
	{
		return default;
	}

	[Token(Token = "0x6000155")]
	[Address(RVA = "0x170420", Offset = "0x16EE20", VA = "0x180170420")]
	public static ShapeData CreateQuad(Vector2 centre, Vector2 size, Color col, Vector2 maskMin, Vector2 maskMax)
	{
		return default;
	}

	[Token(Token = "0x6000156")]
	[Address(RVA = "0x170460", Offset = "0x16EE60", VA = "0x180170460")]
	public static ShapeData CreateSatVal(Vector2 centre, Vector2 size, float value, Vector2 maskMin, Vector2 maskMax)
	{
		return default;
	}

	[Token(Token = "0x6000157")]
	[Address(RVA = "0x170330", Offset = "0x16ED30", VA = "0x180170330")]
	public static ShapeData CreateHueQuad(Vector2 centre, Vector2 size, Vector2 maskMin, Vector2 maskMax)
	{
		return default;
	}

	[Token(Token = "0x6000158")]
	[Address(RVA = "0x1702F0", Offset = "0x16ECF0", VA = "0x1801702F0")]
	public static ShapeData CreateDiamond(Vector2 centre, Vector2 size, Color col, Vector2 maskMin, Vector2 maskMax)
	{
		return default;
	}

	[Token(Token = "0x6000159")]
	[Address(RVA = "0x1704D0", Offset = "0x16EED0", VA = "0x1801704D0")]
	public static ShapeData CreateTriangle(Vector2 a, Vector2 b, Vector2 c, Color col)
	{
		return default;
	}

	[Token(Token = "0x600015A")]
	[Address(RVA = "0x170600", Offset = "0x16F000", VA = "0x180170600")]
	private static float PackFloats(float a, float b)
	{
		return default;
	}
}
