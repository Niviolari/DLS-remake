using System;
using Il2CppDummyDll;

namespace Seb.Vis.UI;

[Token(Token = "0x2000013")]
public readonly struct UIHandle : IEquatable<UIHandle>
{
	[Token(Token = "0x400005B")]
	[FieldOffset(Offset = "0x0")]
	public readonly string stringID;

	[Token(Token = "0x400005C")]
	[FieldOffset(Offset = "0x8")]
	public readonly int intID;

	[Token(Token = "0x400005D")]
	[FieldOffset(Offset = "0xC")]
	private readonly int hashCode;

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x1735E0", Offset = "0x171FE0", VA = "0x1801735E0")]
	public UIHandle(string stringID, int intID = 0)
	{
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x1735B0", Offset = "0x171FB0", VA = "0x1801735B0", Slot = "4")]
	public bool Equals(UIHandle other)
	{
		return default;
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x1735D0", Offset = "0x171FD0", VA = "0x1801735D0", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}
}
