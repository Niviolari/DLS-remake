using Il2CppDummyDll;
using Seb.Vis.Text.Rendering;
using UnityEngine;

namespace Seb.Vis.Text.Demo;

[Token(Token = "0x2000043")]
public class TextRenderComponent : MonoBehaviour
{
	[Token(Token = "0x4000124")]
	[FieldOffset(Offset = "0x20")]
	[Header("Display Settings")]
	public FontExampleLibrary.TypeFace typeface;

	[Token(Token = "0x4000125")]
	[FieldOffset(Offset = "0x24")]
	public FontExampleLibrary.Variant variant;

	[Token(Token = "0x4000126")]
	[FieldOffset(Offset = "0x28")]
	[Multiline(6)]
	public string displayString;

	[Token(Token = "0x4000127")]
	[FieldOffset(Offset = "0x30")]
	public Color colour;

	[Token(Token = "0x4000128")]
	[FieldOffset(Offset = "0x40")]
	public TextRenderer.LayoutSettings layoutSettings;

	[Token(Token = "0x4000129")]
	[FieldOffset(Offset = "0x50")]
	private bool settingsChangedSinceLastUpdate;

	[Token(Token = "0x400012A")]
	[FieldOffset(Offset = "0x58")]
	private TextRenderer textRenderer;

	[Token(Token = "0x6000135")]
	[Address(RVA = "0x171AC0", Offset = "0x1704C0", VA = "0x180171AC0")]
	public TextRenderComponent()
	{
	}
}
