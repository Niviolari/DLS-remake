using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Seb.Vis.Internal;

[Token(Token = "0x200004D")]
public static class SphereGenerator
{
	[Token(Token = "0x200004E")]
	public class Edge
	{
		[Token(Token = "0x4000161")]
		[FieldOffset(Offset = "0x10")]
		public int[] vertexIndices;

		[Token(Token = "0x6000160")]
		[Address(RVA = "0x180430", Offset = "0x17EE30", VA = "0x180180430")]
		public Edge(int[] vertexIndices)
		{
		}
	}

	[Token(Token = "0x200004F")]
	public class FixedSizeList<T>
	{
		[Token(Token = "0x4000162")]
		[FieldOffset(Offset = "0x0")]
		public T[] items;

		[Token(Token = "0x4000163")]
		[FieldOffset(Offset = "0x0")]
		public int nextIndex;

		[Token(Token = "0x6000161")]
		public FixedSizeList(int size)
		{
		}

		[Token(Token = "0x6000162")]
		public void Add(T item)
		{
		}

		[Token(Token = "0x6000163")]
		public void AddRange(IEnumerable<T> items)
		{
		}
	}

	[Token(Token = "0x400015E")]
	[FieldOffset(Offset = "0x0")]
	private static readonly int[] vertexPairs;

	[Token(Token = "0x400015F")]
	[FieldOffset(Offset = "0x8")]
	private static readonly int[] edgeTriplets;

	[Token(Token = "0x4000160")]
	[FieldOffset(Offset = "0x10")]
	private static readonly Vector3[] baseVertices;

	[Token(Token = "0x600015D")]
	[Address(RVA = "0x182740", Offset = "0x181140", VA = "0x180182740")]
	public static Mesh GenerateSphereMesh(int resolution)
	{
		return null;
	}
}
