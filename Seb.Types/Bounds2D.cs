using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Types;

[Token(Token = "0x2000002")]
public readonly struct Bounds2D
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x0")]
	public readonly Vector2 Min;

	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x8")]
	public readonly Vector2 Max;

	[Token(Token = "0x17000001")]
	public Vector2 Size
	{
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x164400", Offset = "0x162E00", VA = "0x180164400")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000002")]
	public Vector2 Centre
	{
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1643D0", Offset = "0x162DD0", VA = "0x1801643D0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000003")]
	public float Width
	{
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x164B00", Offset = "0x163500", VA = "0x180164B00")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000004")]
	public float Height
	{
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x164A80", Offset = "0x163480", VA = "0x180164A80")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000005")]
	public Vector2 BottomLeft
	{
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1649C0", Offset = "0x1633C0", VA = "0x1801649C0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000006")]
	public Vector2 TopRight
	{
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x164AD0", Offset = "0x1634D0", VA = "0x180164AD0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000007")]
	public Vector2 BottomRight
	{
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1649D0", Offset = "0x1633D0", VA = "0x1801649D0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000008")]
	public Vector2 TopLeft
	{
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x164AB0", Offset = "0x1634B0", VA = "0x180164AB0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000009")]
	public Vector2 CentreLeft
	{
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x164A20", Offset = "0x163420", VA = "0x180164A20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000A")]
	public Vector2 CentreRight
	{
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x164A40", Offset = "0x163440", VA = "0x180164A40")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000B")]
	public Vector2 CentreTop
	{
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x164A60", Offset = "0x163460", VA = "0x180164A60")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000C")]
	public Vector2 CentreBottom
	{
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x164A00", Offset = "0x163400", VA = "0x180164A00")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000D")]
	public float Left
	{
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x164A90", Offset = "0x163490", VA = "0x180164A90")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000E")]
	public float Right
	{
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x164AA0", Offset = "0x1634A0", VA = "0x180164AA0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000F")]
	public float Top
	{
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x164AF0", Offset = "0x1634F0", VA = "0x180164AF0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000010")]
	public float Bottom
	{
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x1649F0", Offset = "0x1633F0", VA = "0x1801649F0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1643C0", Offset = "0x162DC0", VA = "0x1801643C0")]
	public Bounds2D(Vector2 min, Vector2 max)
	{
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x164500", Offset = "0x162F00", VA = "0x180164500")]
	public static Bounds2D CreateFromCentreAndSize(Vector2 centre, Vector2 size)
	{
		return default;
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x164590", Offset = "0x162F90", VA = "0x180164590")]
	public static Bounds2D CreateFromTopLeftAndSize(Vector2 topLeft, Vector2 size)
	{
		return default;
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x164430", Offset = "0x162E30", VA = "0x180164430")]
	public static Bounds2D CreateEmpty()
	{
		return default;
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x164960", Offset = "0x163360", VA = "0x180164960")]
	public static Bounds2D Translate(Bounds2D a, Vector2 offset)
	{
		return default;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x1646E0", Offset = "0x1630E0", VA = "0x1801646E0")]
	public static Bounds2D Grow(Bounds2D a, Bounds2D b)
	{
		return default;
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x164740", Offset = "0x163140", VA = "0x180164740")]
	public static Bounds2D Grow(Bounds2D bounds, Vector2 p)
	{
		return default;
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x164790", Offset = "0x163190", VA = "0x180164790")]
	public static Bounds2D Grow(Bounds2D bounds, float growAmount)
	{
		return default;
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x1648B0", Offset = "0x1632B0", VA = "0x1801648B0")]
	public static Bounds2D Shrink(Bounds2D bounds, float amount)
	{
		return default;
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x1646B0", Offset = "0x1630B0", VA = "0x1801646B0")]
	public bool EntirelyInside(Bounds2D parent)
	{
		return default;
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x164840", Offset = "0x163240", VA = "0x180164840")]
	public bool Overlaps(Bounds2D other)
	{
		return default;
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x164870", Offset = "0x163270", VA = "0x180164870")]
	public bool PointInBounds(Vector2 p)
	{
		return default;
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x1645F0", Offset = "0x162FF0", VA = "0x1801645F0")]
	public float DstToCorner(Vector2 p)
	{
		return default;
	}
}
