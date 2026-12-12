using Il2CppDummyDll;

namespace Seb.Vis.UI;

[Token(Token = "0x2000016")]
public class ScrollBarState
{
	[Token(Token = "0x400005F")]
	[FieldOffset(Offset = "0x10")]
	public float dragScrollOffset;

	[Token(Token = "0x4000060")]
	[FieldOffset(Offset = "0x14")]
	public bool isDragging;

	[Token(Token = "0x4000061")]
	[FieldOffset(Offset = "0x18")]
	public float scrollY;

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
	public ScrollBarState()
	{
	}
}
