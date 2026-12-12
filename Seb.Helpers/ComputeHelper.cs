using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Helpers;

[Token(Token = "0x2000052")]
public static class ComputeHelper
{
	[Token(Token = "0x4000168")]
	[FieldOffset(Offset = "0x0")]
	private static readonly uint[] argsBufferArray;

	[Token(Token = "0x4000169")]
	[FieldOffset(Offset = "0x8")]
	private static readonly uint[] singleInstanceRenderArgs;

	[Token(Token = "0x6000174")]
	public static int GetStride<T>()
	{
		return default;
	}

	[Token(Token = "0x6000175")]
	public static void CreateStructuredBuffer_DontShrink<T>(ref ComputeBuffer buffer, List<T> data) where T : struct
	{
	}

	[Token(Token = "0x6000176")]
	[Address(RVA = "0x1802F0", Offset = "0x17ECF0", VA = "0x1801802F0")]
	public static void Release(ComputeBuffer buffer)
	{
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x180300", Offset = "0x17ED00", VA = "0x180180300")]
	public static void Release(params ComputeBuffer[] buffers)
	{
	}

	[Token(Token = "0x6000178")]
	[Address(RVA = "0x17FFC0", Offset = "0x17E9C0", VA = "0x18017FFC0")]
	public static void CreateArgsBuffer(ref ComputeBuffer argsBuffer, Mesh mesh, int numInstances)
	{
	}
}
