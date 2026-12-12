using Il2CppDummyDll;
using Seb.Helpers.InputHandling;
using Seb.Types;
using UnityEngine;

namespace Seb.Helpers;

[Token(Token = "0x2000054")]
public static class InputHelper
{
	[Token(Token = "0x400016E")]
	[FieldOffset(Offset = "0x0")]
	public static IInputSource InputSource;

	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0x8")]
	private static Camera _worldCam;

	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0x10")]
	private static Vector2 prevWorldMousePos;

	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0x18")]
	private static int prevWorldMouseFrame;

	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0x1C")]
	private static int leftMouseDownConsumeFrame;

	[Token(Token = "0x4000173")]
	[FieldOffset(Offset = "0x20")]
	private static int rightMouseDownConsumeFrame;

	[Token(Token = "0x4000174")]
	[FieldOffset(Offset = "0x24")]
	private static int middleMouseDownConsumeFrame;

	[Token(Token = "0x1700002B")]
	public static Vector2 MousePos
	{
		[Token(Token = "0x600017A")]
		[Address(RVA = "0x181A10", Offset = "0x180410", VA = "0x180181A10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700002C")]
	public static string InputStringThisFrame
	{
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x1816B0", Offset = "0x1800B0", VA = "0x1801816B0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700002D")]
	public static bool AnyKeyOrMouseDownThisFrame
	{
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x181530", Offset = "0x17FF30", VA = "0x180181530")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700002E")]
	public static bool AnyKeyOrMouseHeldThisFrame
	{
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x1815B0", Offset = "0x17FFB0", VA = "0x1801815B0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700002F")]
	public static Vector2 MouseScrollDelta
	{
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x181A90", Offset = "0x180490", VA = "0x180181A90")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000030")]
	public static Camera WorldCam
	{
		[Token(Token = "0x600017F")]
		[Address(RVA = "0x181B90", Offset = "0x180590", VA = "0x180181B90")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000031")]
	public static Vector2 MousePosWorld
	{
		[Token(Token = "0x6000180")]
		[Address(RVA = "0x1817A0", Offset = "0x1801A0", VA = "0x1801817A0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000032")]
	public static bool ShiftIsHeld
	{
		[Token(Token = "0x6000181")]
		[Address(RVA = "0x181B10", Offset = "0x180510", VA = "0x180181B10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000033")]
	public static bool CtrlIsHeld
	{
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x181630", Offset = "0x180030", VA = "0x180181630")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000034")]
	public static bool AltIsHeld
	{
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x1814B0", Offset = "0x17FEB0", VA = "0x1801814B0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000184")]
	[Address(RVA = "0x180820", Offset = "0x17F220", VA = "0x180180820")]
	public static bool IsKeyDownThisFrame(KeyCode key)
	{
		return default;
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0x1808A0", Offset = "0x17F2A0", VA = "0x1801808A0")]
	public static bool IsKeyHeld(KeyCode key)
	{
		return default;
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0x180C60", Offset = "0x17F660", VA = "0x180180C60")]
	public static bool IsMouseInGameWindow()
	{
		return default;
	}

	[Token(Token = "0x6000187")]
	[Address(RVA = "0x180F60", Offset = "0x17F960", VA = "0x180180F60")]
	public static bool MouseInBounds_ScreenSpace(Vector2 centre, Vector2 size)
	{
		return default;
	}

	[Token(Token = "0x6000188")]
	[Address(RVA = "0x180ED0", Offset = "0x17F8D0", VA = "0x180180ED0")]
	public static bool MouseInBounds_ScreenSpace(Bounds2D bounds)
	{
		return default;
	}

	[Token(Token = "0x6000189")]
	[Address(RVA = "0x181030", Offset = "0x17FA30", VA = "0x180181030")]
	public static bool MouseInPoint_ScreenSpace(Vector2 centre, float radius)
	{
		return default;
	}

	[Token(Token = "0x600018A")]
	[Address(RVA = "0x181250", Offset = "0x17FC50", VA = "0x180181250")]
	public static bool MouseInsidePoint_World(Vector2 centre, float radius)
	{
		return default;
	}

	[Token(Token = "0x600018B")]
	[Address(RVA = "0x181180", Offset = "0x17FB80", VA = "0x180181180")]
	public static bool MouseInsideBounds_World(Vector2 centre, Vector2 size)
	{
		return default;
	}

	[Token(Token = "0x600018C")]
	[Address(RVA = "0x1810F0", Offset = "0x17FAF0", VA = "0x1801810F0")]
	public static bool MouseInsideBounds_World(Bounds2D bounds)
	{
		return default;
	}

	[Token(Token = "0x600018D")]
	[Address(RVA = "0x180BA0", Offset = "0x17F5A0", VA = "0x180180BA0")]
	public static bool IsMouseHeld(MouseButton button)
	{
		return default;
	}

	[Token(Token = "0x600018E")]
	[Address(RVA = "0x180920", Offset = "0x17F320", VA = "0x180180920")]
	public static bool IsMouseDownThisFrame(MouseButton button, bool consumeEvent = false)
	{
		return default;
	}

	[Token(Token = "0x600018F")]
	[Address(RVA = "0x1806D0", Offset = "0x17F0D0", VA = "0x1801806D0")]
	public static bool IsAnyMouseButtonDownThisFrame_IgnoreConsumed()
	{
		return default;
	}

	[Token(Token = "0x6000190")]
	[Address(RVA = "0x180560", Offset = "0x17EF60", VA = "0x180180560")]
	public static void ConsumeMouseButtonDownEvent(MouseButton button)
	{
	}

	[Token(Token = "0x6000191")]
	[Address(RVA = "0x180DD0", Offset = "0x17F7D0", VA = "0x180180DD0")]
	private static bool MouseDownEventIsConsumed(MouseButton button)
	{
		return default;
	}

	[Token(Token = "0x6000192")]
	[Address(RVA = "0x180D10", Offset = "0x17F710", VA = "0x180180D10")]
	public static bool IsMouseUpThisFrame(MouseButton button)
	{
		return default;
	}

	[Token(Token = "0x6000193")]
	[Address(RVA = "0x180640", Offset = "0x17F040", VA = "0x180180640")]
	public static void CopyToClipboard(string s)
	{
	}

	[Token(Token = "0x6000194")]
	[Address(RVA = "0x180690", Offset = "0x17F090", VA = "0x180180690")]
	public static string GetClipboardContents()
	{
		return null;
	}

	[Token(Token = "0x6000195")]
	[Address(RVA = "0x181310", Offset = "0x17FD10", VA = "0x180181310")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void Reset()
	{
	}
}
