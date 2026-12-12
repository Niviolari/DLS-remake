using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Helpers;

[Token(Token = "0x2000055")]
public static class Maths
{
	[Token(Token = "0x6000197")]
	[Address(RVA = "0x182050", Offset = "0x180A50", VA = "0x180182050")]
	public static float EaseQuadInOut(float t)
	{
		return default;
	}

	[Token(Token = "0x6000198")]
	[Address(RVA = "0x182540", Offset = "0x180F40", VA = "0x180182540")]
	public static float TriangleAreaSigned2D(Vector2 a, Vector2 b, Vector2 c)
	{
		return default;
	}

	[Token(Token = "0x6000199")]
	[Address(RVA = "0x182360", Offset = "0x180D60", VA = "0x180182360")]
	public static bool PointInCircle2D(Vector2 point, Vector2 circleCentre, float circleRadius)
	{
		return default;
	}

	[Token(Token = "0x600019A")]
	[Address(RVA = "0x1825A0", Offset = "0x180FA0", VA = "0x1801825A0")]
	public static bool TriangleContainsPoint(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
	{
		return default;
	}

	[Token(Token = "0x600019B")]
	[Address(RVA = "0x1822F0", Offset = "0x180CF0", VA = "0x1801822F0")]
	public static bool PointInBox2D(Vector2 point, Vector2 boxCentre, Vector2 boxSize)
	{
		return default;
	}

	[Token(Token = "0x600019C")]
	[Address(RVA = "0x181D70", Offset = "0x180770", VA = "0x180181D70")]
	public static bool BoxesOverlap(Vector2 centreA, Vector2 sizeA, Vector2 centreB, Vector2 sizeB)
	{
		return default;
	}

	[Token(Token = "0x600019D")]
	[Address(RVA = "0x181F00", Offset = "0x180900", VA = "0x180181F00")]
	public static Vector3 ClosestPointOnLineSegment(Vector3 p, Vector3 a1, Vector3 a2)
	{
		return default;
	}

	[Token(Token = "0x600019E")]
	[Address(RVA = "0x1823A0", Offset = "0x180DA0", VA = "0x1801823A0")]
	public static float SqrDistanceToLineSegment(Vector3 p, Vector3 a1, Vector3 a2)
	{
		return default;
	}

	[Token(Token = "0x600019F")]
	[Address(RVA = "0x1820D0", Offset = "0x180AD0", VA = "0x1801820D0")]
	public static (bool, Vector2) LineIntersectsLine(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2)
	{
		return default;
	}

	[Token(Token = "0x60001A0")]
	[Address(RVA = "0x181C70", Offset = "0x180670", VA = "0x180181C70")]
	public static Vector2 Abs(Vector2 vec)
	{
		return default;
	}

	[Token(Token = "0x60001A1")]
	[Address(RVA = "0x1820B0", Offset = "0x180AB0", VA = "0x1801820B0")]
	public static float Lerp(float a, float b, float t)
	{
		return default;
	}

	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x181CE0", Offset = "0x1806E0", VA = "0x180181CE0")]
	public static float AbsoluteMax(float a, float b)
	{
		return default;
	}

	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x181D00", Offset = "0x180700", VA = "0x180181D00")]
	public static bool ApproximatelyEqual(float a, float b)
	{
		return default;
	}

	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x181E70", Offset = "0x180870", VA = "0x180181E70")]
	public static float Clamp01(float t)
	{
		return default;
	}

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x182530", Offset = "0x180F30", VA = "0x180182530")]
	public static float Square(float x)
	{
		return default;
	}

	[Token(Token = "0x60001A6")]
	[Address(RVA = "0x182040", Offset = "0x180A40", VA = "0x180182040")]
	public static float Cube(float x)
	{
		return default;
	}

	[Token(Token = "0x60001A7")]
	[Address(RVA = "0x182710", Offset = "0x181110", VA = "0x180182710")]
	public static int TwosComplement(uint unsignedValue, int numBits)
	{
		return default;
	}
}
