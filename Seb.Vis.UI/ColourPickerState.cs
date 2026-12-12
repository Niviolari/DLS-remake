using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.UI;

[Token(Token = "0x2000018")]
public class ColourPickerState
{
	[Token(Token = "0x4000064")]
	[FieldOffset(Offset = "0x10")]
	public float hue;

	[Token(Token = "0x4000065")]
	[FieldOffset(Offset = "0x14")]
	public float sat;

	[Token(Token = "0x4000066")]
	[FieldOffset(Offset = "0x18")]
	public float val;

	[Token(Token = "0x4000067")]
	[FieldOffset(Offset = "0x1C")]
	public bool satValHandleSelected;

	[Token(Token = "0x4000068")]
	[FieldOffset(Offset = "0x1D")]
	public bool hueHandleSelected;

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x164E50", Offset = "0x163850", VA = "0x180164E50")]
	public Color GetRGB()
	{
		return default;
	}

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x164E90", Offset = "0x163890", VA = "0x180164E90")]
	public void SetRGB(Color col)
	{
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x164E40", Offset = "0x163840", VA = "0x180164E40")]
	public ColourPickerState()
	{
	}
}
