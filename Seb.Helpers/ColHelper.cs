using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Helpers;

[Token(Token = "0x2000051")]
public class ColHelper
{
	[Token(Token = "0x6000164")]
	[Address(RVA = "0x17FA10", Offset = "0x17E410", VA = "0x18017FA10")]
	public static Color MakeCol(float value)
	{
		return default;
	}

	[Token(Token = "0x6000165")]
	[Address(RVA = "0x17F9B0", Offset = "0x17E3B0", VA = "0x18017F9B0")]
	public static Color MakeCol(double value)
	{
		return default;
	}

	[Token(Token = "0x6000166")]
	[Address(RVA = "0x17F9E0", Offset = "0x17E3E0", VA = "0x18017F9E0")]
	public static Color MakeCol(double r, double g, double b)
	{
		return default;
	}

	[Token(Token = "0x6000167")]
	[Address(RVA = "0x17F8C0", Offset = "0x17E2C0", VA = "0x18017F8C0")]
	public static Color MakeCol255(int v)
	{
		return default;
	}

	[Token(Token = "0x6000168")]
	[Address(RVA = "0x17F860", Offset = "0x17E260", VA = "0x18017F860")]
	public static Color MakeCol255(int r, int g, int b)
	{
		return default;
	}

	[Token(Token = "0x6000169")]
	[Address(RVA = "0x17F810", Offset = "0x17E210", VA = "0x18017F810")]
	public static Color MakeCol255(int r, int g, int b, int a)
	{
		return default;
	}

	[Token(Token = "0x600016A")]
	[Address(RVA = "0x17F920", Offset = "0x17E320", VA = "0x18017F920")]
	public static Color MakeCol(string hex)
	{
		return default;
	}

	[Token(Token = "0x600016B")]
	[Address(RVA = "0x17FAC0", Offset = "0x17E4C0", VA = "0x18017FAC0")]
	public static bool TryParseHexCode(ReadOnlySpan<char> code, out Color col)
	{
		return default;
	}

	[Token(Token = "0x600016C")]
	[Address(RVA = "0x17FA80", Offset = "0x17E480", VA = "0x18017FA80")]
	public static bool ShouldUseBlackText(Color backgroundCol)
	{
		return default;
	}

	[Token(Token = "0x600016D")]
	[Address(RVA = "0x17F7E0", Offset = "0x17E1E0", VA = "0x18017F7E0")]
	public static float Luminance(Color col)
	{
		return default;
	}

	[Token(Token = "0x600016E")]
	[Address(RVA = "0x17FA30", Offset = "0x17E430", VA = "0x18017FA30")]
	public static float Saturation(Color col)
	{
		return default;
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0x17F650", Offset = "0x17E050", VA = "0x18017F650")]
	public static Color Darken(Color col, float darkenAmount, float desaturateAmount = 0f)
	{
		return default;
	}

	[Token(Token = "0x6000170")]
	[Address(RVA = "0x17F600", Offset = "0x17E000", VA = "0x18017F600")]
	public static Color Brighten(Color col, float brightenAmount, float saturateAmount = 0f)
	{
		return default;
	}

	[Token(Token = "0x6000171")]
	[Address(RVA = "0x17F6A0", Offset = "0x17E0A0", VA = "0x18017F6A0")]
	public static (float, float, float) GetHSV(Color col)
	{
		return default;
	}

	[Token(Token = "0x6000172")]
	[Address(RVA = "0x17F780", Offset = "0x17E180", VA = "0x18017F780")]
	public static float GetValue_HSV(Color col)
	{
		return default;
	}

	[Token(Token = "0x6000173")]
	[Address(RVA = "0x17FEA0", Offset = "0x17E8A0", VA = "0x18017FEA0")]
	public static Color TweakHSV(Color col, float deltaH, float deltaS, float deltaV)
	{
		return default;
	}
}
