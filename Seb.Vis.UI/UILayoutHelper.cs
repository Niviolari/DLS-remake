using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.UI;

[Token(Token = "0x2000014")]
public static class UILayoutHelper
{
	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x173810", Offset = "0x172210", VA = "0x180173810")]
	public static (Vector2, Vector2) HorizontalLayout(int numElements, int elementIndex, Vector2 centre, Vector2 size, float spacing = 0.5f)
	{
		return default;
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x173670", Offset = "0x172070", VA = "0x180173670")]
	public static Vector2 CalculateCentre(Vector2 pos, Vector2 size, Anchor anchor)
	{
		return default;
	}
}
