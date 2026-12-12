using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Helpers.InputHandling;

[Token(Token = "0x2000059")]
public class UnityInputSource : IInputSource
{
	[Token(Token = "0x1700003A")]
	public Vector2 MousePosition
	{
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x183C70", Offset = "0x182670", VA = "0x180183C70", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700003B")]
	public bool AnyKeyOrMouseDownThisFrame
	{
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0x183C40", Offset = "0x182640", VA = "0x180183C40", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700003C")]
	public bool AnyKeyOrMouseHeldThisFrame
	{
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0x183C50", Offset = "0x182650", VA = "0x180183C50", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700003D")]
	public string InputString
	{
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x183C60", Offset = "0x182660", VA = "0x180183C60", Slot = "7")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700003E")]
	public Vector2 MouseScrollDelta
	{
		[Token(Token = "0x60001C2")]
		[Address(RVA = "0x183CA0", Offset = "0x1826A0", VA = "0x180183CA0", Slot = "8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x183C00", Offset = "0x182600", VA = "0x180183C00", Slot = "9")]
	public bool IsKeyDownThisFrame(KeyCode key)
	{
		return default;
	}

	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x183C20", Offset = "0x182620", VA = "0x180183C20", Slot = "10")]
	public bool IsKeyUpThisFrame(KeyCode key)
	{
		return default;
	}

	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x183C10", Offset = "0x182610", VA = "0x180183C10", Slot = "11")]
	public bool IsKeyHeld(KeyCode key)
	{
		return default;
	}

	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x183C30", Offset = "0x182630", VA = "0x180183C30", Slot = "12")]
	public bool IsMouseDownThisFrame(MouseButton button)
	{
		return default;
	}

	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
	public UnityInputSource()
	{
	}
}
