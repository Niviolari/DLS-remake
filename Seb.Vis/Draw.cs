using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Seb.Types;
using Seb.Vis.Internal;
using Seb.Vis.Text.FontLoading;
using Seb.Vis.Text.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace Seb.Vis;

[Token(Token = "0x2000006")]
public static class Draw
{
	[Token(Token = "0x2000007")]
	public readonly struct ID
	{
		[Token(Token = "0x4000026")]
		[FieldOffset(Offset = "0x0")]
		public readonly int index;

		[Token(Token = "0x6000052")]
		[Address(RVA = "0x16EEB0", Offset = "0x16D8B0", VA = "0x18016EEB0")]
		public ID(int index)
		{
		}
	}

	[Token(Token = "0x2000008")]
	public readonly struct LayerInfo
	{
		[Token(Token = "0x4000027")]
		[FieldOffset(Offset = "0x0")]
		public readonly Vector2 offset;

		[Token(Token = "0x4000028")]
		[FieldOffset(Offset = "0x8")]
		public readonly float scale;

		[Token(Token = "0x4000029")]
		[FieldOffset(Offset = "0xC")]
		public readonly bool useScreenSpace;

		[Token(Token = "0x6000053")]
		[Address(RVA = "0x16FA00", Offset = "0x16E400", VA = "0x18016FA00")]
		public LayerInfo(Vector2 offset, float scale, bool useScreenSpace)
		{
		}
	}

	[Token(Token = "0x2000009")]
	public class MaskScope : IDisposable
	{
		[Token(Token = "0x400002A")]
		[FieldOffset(Offset = "0x10")]
		public Vector2 boundsMax;

		[Token(Token = "0x400002B")]
		[FieldOffset(Offset = "0x18")]
		public Vector2 boundsMin;

		[Token(Token = "0x6000054")]
		[Address(RVA = "0x16FA70", Offset = "0x16E470", VA = "0x18016FA70", Slot = "4")]
		public void Dispose()
		{
		}

		[Token(Token = "0x6000055")]
		[Address(RVA = "0x16FCA0", Offset = "0x16E6A0", VA = "0x18016FCA0")]
		public void Init(Vector2 min, Vector2 max)
		{
		}

		[Token(Token = "0x6000056")]
		[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
		public MaskScope()
		{
		}
	}

	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0x0")]
	private static Drawer<ShapeData> shapeDrawer;

	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x8")]
	private static Drawer<TextDrawData> textDrawer;

	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0x10")]
	private static FontData[] defaultFontsData;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x18")]
	private static CommandBuffer cmd;

	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x20")]
	private static int lastDispatchFrame;

	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0x24")]
	private static int camInitFrame;

	[Token(Token = "0x400001D")]
	[FieldOffset(Offset = "0x28")]
	private static bool isInitSinceCleanup;

	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0x30")]
	private static Mesh quadMesh;

	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0x38")]
	private static Mesh sphereMesh;

	[Token(Token = "0x4000020")]
	[FieldOffset(Offset = "0x40")]
	private static readonly Scope<MaskScope> maskScopes;

	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0x48")]
	private static Vector2 activeMaskMin;

	[Token(Token = "0x4000022")]
	[FieldOffset(Offset = "0x50")]
	private static Vector2 activeMaskMax;

	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0x58")]
	private static (int lastInitFrame, bool lastInitPlayMode, bool initialized) initState;

	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0x60")]
	private static readonly Stack<LayerInfo> layers;

	[Token(Token = "0x4000025")]
	[FieldOffset(Offset = "0x68")]
	[CompilerGenerated]
	private static Action<CommandBuffer> m_OnDraw;

	[Token(Token = "0x14000001")]
	public static event Action<CommandBuffer> OnDraw
	{
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x169DC0", Offset = "0x1687C0", VA = "0x180169DC0")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x169ED0", Offset = "0x1688D0", VA = "0x180169ED0")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x168D60", Offset = "0x167760", VA = "0x180168D60")]
	public static void StartLayer(Vector2 offset, float scale, bool useScreenSpace)
	{
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x168BE0", Offset = "0x1675E0", VA = "0x180168BE0")]
	public static void StartLayerIfNotInMatching(Vector2 offset, float scale, bool useScreenSpace)
	{
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x165AF0", Offset = "0x1644F0", VA = "0x180165AF0")]
	public static MaskScope BeginMaskScope(Vector2 maskBoundsMin, Vector2 maskBoundsMax)
	{
		return null;
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x1666F0", Offset = "0x1650F0", VA = "0x1801666F0")]
	public static (Vector2, Vector2) GetActiveMaskMinMax()
	{
		return default;
	}

	[Token(Token = "0x6000030")]
	[Address(RVA = "0x1691B0", Offset = "0x167BB0", VA = "0x1801691B0")]
	public static void Text(FontType font, string text, float fontSize, Vector2 pos, Anchor anchor, Color col, float lineSpacing = 1f)
	{
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x168F60", Offset = "0x167960", VA = "0x180168F60")]
	public static void Text(FontType font, char[] text, int textLength, float fontSize, Vector2 pos, Anchor anchor, Color col, float lineSpacing = 1f)
	{
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x1693E0", Offset = "0x167DE0", VA = "0x1801693E0")]
	public static void Triangle(Vector2 a, Vector2 b, Vector2 c, Color col)
	{
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x166140", Offset = "0x164B40", VA = "0x180166140")]
	public static void Diamond(Vector2 pos, Vector2 size, Color col)
	{
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x1689F0", Offset = "0x1673F0", VA = "0x1801689F0")]
	public static void SatValQuad(Vector2 centre, Vector2 size, float hue)
	{
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x1667A0", Offset = "0x1651A0", VA = "0x1801667A0")]
	public static void HueQuad(Vector2 centre, Vector2 size)
	{
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x167D70", Offset = "0x166770", VA = "0x180167D70")]
	public static void Point(Vector2 centre, float radius, Color col)
	{
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x166580", Offset = "0x164F80", VA = "0x180166580")]
	public static void Ellipse(Vector2 centre, Vector2 size, Color col)
	{
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x168B60", Offset = "0x167560", VA = "0x180168B60")]
	public static void ShapeBatch(ShapeData[] shapes)
	{
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x1681E0", Offset = "0x166BE0", VA = "0x1801681E0")]
	public static void Quad(Vector2 centre, Vector2 size, Color col)
	{
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x167530", Offset = "0x165F30", VA = "0x180167530")]
	public static void Line(Vector2 a, Vector2 b, float thickness, Color col, float t = 1f)
	{
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x167150", Offset = "0x165B50", VA = "0x180167150")]
	public static void LinePath(Vector2[] points, float thickness, Color col, float animT = 1f)
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x165400", Offset = "0x163E00", VA = "0x180165400")]
	public static void Arrow(Vector2 start, Vector2 end, float thickness, Color col, float t = 1f)
	{
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x1654D0", Offset = "0x163ED0", VA = "0x1801654D0")]
	public static void Arrow(Vector2 start, Vector2 end, float thickness, float headLength, float headAngleDeg, Color col, float t = 1f)
	{
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x168350", Offset = "0x166D50", VA = "0x180168350")]
	public static void QuadraticBezier(Vector2 p0, Vector2 p1, Vector2 p2, float thickness, Color col, int resolution)
	{
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x167F10", Offset = "0x166910", VA = "0x180167F10")]
	public static void QuadMinMax(Vector2 min, Vector2 max, Color col)
	{
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x168000", Offset = "0x166A00", VA = "0x180168000")]
	public static void QuadOutline(Vector2 centre, Vector2 size, float thickness, Color col)
	{
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x165C20", Offset = "0x164620", VA = "0x180165C20")]
	public static Vector2 CalculateTextBoundsSize(ReadOnlySpan<char> text, float fontSize, FontType font, float lineSpacing = 1f)
	{
		return default;
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x165D40", Offset = "0x164740", VA = "0x180165D40")]
	public static TextRenderer.BoundingBox CalculateTextBounds(ReadOnlySpan<char> text, FontType font, float fontSize, Vector2 pos, Anchor anchor, float lineSpacing = 1f)
	{
		return default;
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x167080", Offset = "0x165A80", VA = "0x180167080")]
	public static bool IsPointInsideActiveMask(Vector2 p)
	{
		return default;
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x168820", Offset = "0x167220", VA = "0x180168820")]
	public static ID ReserveQuad()
	{
		return default;
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x167750", Offset = "0x166150", VA = "0x180167750")]
	public static void ModifyQuad(ID id, Vector2 centre, Vector2 size, Color col)
	{
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x1662B0", Offset = "0x164CB0", VA = "0x1801662B0")]
	private static void DispatchAll()
	{
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x167890", Offset = "0x166290", VA = "0x180167890")]
	private static void OnPreRender(Camera cam)
	{
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x166020", Offset = "0x164A20", VA = "0x180166020")]
	private static void Cleanup()
	{
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x166900", Offset = "0x165300", VA = "0x180166900")]
	private static void Init()
	{
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x168650", Offset = "0x167050", VA = "0x180168650")]
	private static void RegisterCallbacks()
	{
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x166E80", Offset = "0x165880", VA = "0x180166E80")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void InitializeOnLoad()
	{
	}
}
