using System.Collections.Generic;
using Il2CppDummyDll;
using Seb.Types;
using UnityEngine;
using UnityEngine.Rendering;

namespace Seb.Vis.Internal;

[Token(Token = "0x2000046")]
public class InstancedDrawer<T> : Drawer<T> where T : struct
{
	[Token(Token = "0x2000047")]
	public class DrawMaterial
	{
		[Token(Token = "0x4000140")]
		[FieldOffset(Offset = "0x0")]
		public Material material;

		[Token(Token = "0x600014C")]
		public DrawMaterial()
		{
		}

		[Token(Token = "0x600014D")]
		public DrawMaterial(Shader shader)
		{
		}
	}

	[Token(Token = "0x4000133")]
	[FieldOffset(Offset = "0x0")]
	private static readonly int instanceDataID;

	[Token(Token = "0x4000134")]
	[FieldOffset(Offset = "0x0")]
	private static readonly int instanceOffsetID;

	[Token(Token = "0x4000135")]
	[FieldOffset(Offset = "0x0")]
	private static readonly int transformOffsetID;

	[Token(Token = "0x4000136")]
	[FieldOffset(Offset = "0x0")]
	private static readonly int transformScaleID;

	[Token(Token = "0x4000137")]
	[FieldOffset(Offset = "0x0")]
	private static readonly int screenSpaceID;

	[Token(Token = "0x4000138")]
	[FieldOffset(Offset = "0x0")]
	private readonly List<uint> allArgs;

	[Token(Token = "0x4000139")]
	[FieldOffset(Offset = "0x0")]
	protected readonly Pool<DrawMaterial> materialPool;

	[Token(Token = "0x400013A")]
	[FieldOffset(Offset = "0x0")]
	protected readonly Mesh mesh;

	[Token(Token = "0x400013B")]
	[FieldOffset(Offset = "0x0")]
	protected readonly Shader shader;

	[Token(Token = "0x400013C")]
	[FieldOffset(Offset = "0x0")]
	protected ComputeBuffer argsBuf;

	[Token(Token = "0x400013D")]
	[FieldOffset(Offset = "0x0")]
	protected int groupIndex;

	[Token(Token = "0x400013E")]
	[FieldOffset(Offset = "0x0")]
	private bool hasSetDataThisFrame;

	[Token(Token = "0x400013F")]
	[FieldOffset(Offset = "0x0")]
	protected ComputeBuffer instanceBuf;

	[Token(Token = "0x6000142")]
	public InstancedDrawer(Mesh mesh, Shader shader)
	{
	}

	[Token(Token = "0x6000143")]
	protected override void InitFrame()
	{
	}

	[Token(Token = "0x6000144")]
	protected override void DrawLayer(CommandBuffer cmd, int startIndex, int count, Draw.LayerInfo layerInfo)
	{
	}

	[Token(Token = "0x6000145")]
	public override void Release()
	{
	}

	[Token(Token = "0x6000146")]
	protected void InitArgs(List<uint> counts)
	{
	}

	[Token(Token = "0x6000147")]
	private static void CreateEmptyArgsBuffer(ref ComputeBuffer argsBuffer, int numInstances)
	{
	}

	[Token(Token = "0x6000148")]
	private static void CreateStructuredBuffer(ref ComputeBuffer buffer, List<T> data)
	{
	}

	[Token(Token = "0x6000149")]
	private static void ReleaseBuffer(ComputeBuffer buffer)
	{
	}

	[Token(Token = "0x600014A")]
	private static int GetStride()
	{
		return default;
	}
}
