using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Seb.Vis.UI;

[Token(Token = "0x200001A")]
public class InputFieldState
{
	[Token(Token = "0x200001B")]
	public struct TriggerState
	{
		[Token(Token = "0x4000073")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public float lastManualTime;

		[Token(Token = "0x4000074")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
		public float lastAutoTiggerTime;
	}

	[Token(Token = "0x4000069")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public TriggerState arrowKeyTrigger;

	[Token(Token = "0x400006A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public TriggerState backspaceTrigger;

	[Token(Token = "0x400006B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public int cursorBeforeCharIndex;

	[Token(Token = "0x400006C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
	public TriggerState deleteTrigger;

	[Token(Token = "0x400006D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
	public bool isMouseDownInBounds;

	[Token(Token = "0x400006E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2D")]
	public bool isSelecting;

	[Token(Token = "0x400006F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public float lastInputTime;

	[Token(Token = "0x4000070")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
	public int selectionStartIndex;

	[Token(Token = "0x17000022")]
	public string text
	{
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x16F9A0", Offset = "0x16E3A0", VA = "0x18016F9A0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x16F9C0", Offset = "0x16E3C0", VA = "0x18016F9C0")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000023")]
	public bool focused
	{
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x16F990", Offset = "0x16E390", VA = "0x18016F990")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x16F9B0", Offset = "0x16E3B0", VA = "0x18016F9B0")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000024")]
	public int SelectionMinIndex
	{
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x16F980", Offset = "0x16E380", VA = "0x18016F980")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000025")]
	public int SelectionMaxIndex
	{
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x16F970", Offset = "0x16E370", VA = "0x18016F970")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x16EEC0", Offset = "0x16D8C0", VA = "0x18016EEC0")]
	public void ClearText()
	{
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x16F5E0", Offset = "0x16DFE0", VA = "0x18016F5E0")]
	public void SetFocus(bool newFocusState)
	{
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x16EFC0", Offset = "0x16D9C0", VA = "0x18016EFC0")]
	public void Delete(bool deleteLeft, [Optional] Func<string, bool> validation)
	{
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x16F4C0", Offset = "0x16DEC0", VA = "0x18016F4C0")]
	public void SelectAll()
	{
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x16F560", Offset = "0x16DF60", VA = "0x18016F560")]
	public void SetCursorIndex(int i, bool select = false)
	{
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x16F930", Offset = "0x16E330", VA = "0x18016F930")]
	public void UpdateLastInputTime()
	{
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x16F620", Offset = "0x16E020", VA = "0x18016F620")]
	public void SetText(string newText, bool focus = true)
	{
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x16F6C0", Offset = "0x16E0C0", VA = "0x18016F6C0")]
	public void TryInsertText(string textToAdd, [Optional] Func<string, bool> validation)
	{
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x16F200", Offset = "0x16DC00", VA = "0x18016F200")]
	public void IncrementCursor(bool select = false)
	{
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x16EEF0", Offset = "0x16D8F0", VA = "0x18016EEF0")]
	public void DecrementCursor(bool select = false)
	{
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x16F2D0", Offset = "0x16DCD0", VA = "0x18016F2D0")]
	public int NextWordEndIndex()
	{
		return default;
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x16F3E0", Offset = "0x16DDE0", VA = "0x18016F3E0")]
	public int PrevWordIndex()
	{
		return default;
	}

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x16F950", Offset = "0x16E350", VA = "0x18016F950")]
	public InputFieldState()
	{
	}
}
