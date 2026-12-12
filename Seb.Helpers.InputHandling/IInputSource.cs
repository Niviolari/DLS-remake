using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Helpers.InputHandling;

[Token(Token = "0x2000058")]
public interface IInputSource
{
	[Token(Token = "0x17000035")]
	Vector2 MousePosition
	{
		[Token(Token = "0x60001AF")]
		get;
	}

	[Token(Token = "0x17000036")]
	bool AnyKeyOrMouseDownThisFrame
	{
		[Token(Token = "0x60001B0")]
		get;
	}

	[Token(Token = "0x17000037")]
	bool AnyKeyOrMouseHeldThisFrame
	{
		[Token(Token = "0x60001B1")]
		get;
	}

	[Token(Token = "0x17000038")]
	string InputString
	{
		[Token(Token = "0x60001B2")]
		get;
	}

	[Token(Token = "0x17000039")]
	Vector2 MouseScrollDelta
	{
		[Token(Token = "0x60001B3")]
		get;
	}

	[Token(Token = "0x60001B4")]
	bool IsKeyDownThisFrame(KeyCode key);

	[Token(Token = "0x60001B5")]
	bool IsKeyUpThisFrame(KeyCode key);

	[Token(Token = "0x60001B6")]
	bool IsKeyHeld(KeyCode key);

	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x180470", Offset = "0x17EE70", VA = "0x180180470", Slot = "8")]
	bool IsMouseDownThisFrame(MouseButton button)
	{
		return default;
	}

	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x180510", Offset = "0x17EF10", VA = "0x180180510", Slot = "9")]
	bool IsMouseUpThisFrame(MouseButton button)
	{
		return default;
	}

	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x1804C0", Offset = "0x17EEC0", VA = "0x1801804C0", Slot = "10")]
	bool IsMouseHeld(MouseButton button)
	{
		return default;
	}

	[Token(Token = "0x60001BA")]
	[Address(RVA = "0x180460", Offset = "0x17EE60", VA = "0x180180460")]
	static KeyCode GetMouseKeyCode(MouseButton mouseButton)
	{
		return default;
	}
}
