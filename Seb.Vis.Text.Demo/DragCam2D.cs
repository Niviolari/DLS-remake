using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.Text.Demo;

[Token(Token = "0x200003D")]
public class DragCam2D : MonoBehaviour
{
	[Token(Token = "0x400010A")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float zoomSpeed;

	[Token(Token = "0x400010B")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private Vector2 zoomRange;

	[Token(Token = "0x400010C")]
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	private bool zoomToMouse;

	[Token(Token = "0x400010D")]
	[FieldOffset(Offset = "0x30")]
	private Camera cam;

	[Token(Token = "0x400010E")]
	[FieldOffset(Offset = "0x38")]
	private Vector2 mouseDragScreenPosOld;

	[Token(Token = "0x600012E")]
	[Address(RVA = "0x165350", Offset = "0x163D50", VA = "0x180165350")]
	private void Start()
	{
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x164F60", Offset = "0x163960", VA = "0x180164F60")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0x164F40", Offset = "0x163940", VA = "0x180164F40")]
	private float GetScrollInput()
	{
		return default;
	}

	[Token(Token = "0x6000131")]
	[Address(RVA = "0x1653E0", Offset = "0x163DE0", VA = "0x1801653E0")]
	public DragCam2D()
	{
	}
}
