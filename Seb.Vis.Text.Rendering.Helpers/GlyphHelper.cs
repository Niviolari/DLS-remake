using System.Collections.Generic;
using Il2CppDummyDll;
using Seb.Vis.Text.FontLoading;
using UnityEngine;

namespace Seb.Vis.Text.Rendering.Helpers;

[Token(Token = "0x2000031")]
public static class GlyphHelper
{
	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x16E7D0", Offset = "0x16D1D0", VA = "0x18016E7D0")]
	public static Vector2[][] ProcessContours(int[] contourEndIndices, FontParser.Point[] points, float scale)
	{
		return null;
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x16E4D0", Offset = "0x16CED0", VA = "0x18016E4D0")]
	private static List<Vector2> MakeMonotonic(List<Vector2> original)
	{
		return null;
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x16EC90", Offset = "0x16D690", VA = "0x18016EC90")]
	private static (Vector2, Vector2, Vector2, Vector2) SplitAtTurningPointY(Vector2 p0, Vector2 p1, Vector2 p2)
	{
		return default;
	}
}
