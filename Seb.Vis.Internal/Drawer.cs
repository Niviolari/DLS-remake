using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Rendering;

namespace Seb.Vis.Internal;

[Token(Token = "0x2000044")]
public abstract class Drawer<T> where T : struct
{
	[Token(Token = "0x400012B")]
	[FieldOffset(Offset = "0x0")]
	public readonly List<T> allDrawData;

	[Token(Token = "0x400012C")]
	[FieldOffset(Offset = "0x0")]
	private readonly List<Draw.LayerInfo> layers;

	[Token(Token = "0x400012D")]
	[FieldOffset(Offset = "0x0")]
	protected readonly List<uint> layerSizes;

	[Token(Token = "0x400012E")]
	[FieldOffset(Offset = "0x0")]
	private int lastDrawFrame;

	[Token(Token = "0x400012F")]
	[FieldOffset(Offset = "0x0")]
	private int layerDrawIndex;

	[Token(Token = "0x4000130")]
	[FieldOffset(Offset = "0x0")]
	private bool released;

	[Token(Token = "0x4000131")]
	[FieldOffset(Offset = "0x0")]
	private int startIndex;

	[Token(Token = "0x1700002A")]
	public int CurrDrawDataIndex
	{
		[Token(Token = "0x6000136")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000137")]
	private void Reset()
	{
	}

	[Token(Token = "0x6000138")]
	public void StartNewLayer(Draw.LayerInfo layerInfo)
	{
	}

	[Token(Token = "0x6000139")]
	public void AddToLayer(T drawData)
	{
	}

	[Token(Token = "0x600013A")]
	public void AddToLayer(T[] drawData)
	{
	}

	[Token(Token = "0x600013B")]
	public void DrawNextLayer(CommandBuffer cmd)
	{
	}

	[Token(Token = "0x600013C")]
	protected abstract void DrawLayer(CommandBuffer cmd, int startIndex, int count, Draw.LayerInfo layerInfo);

	[Token(Token = "0x600013D")]
	protected abstract void InitFrame();

	[Token(Token = "0x600013E")]
	protected virtual void OnLayerAdded(Draw.LayerInfo layerInfo)
	{
	}

	[Token(Token = "0x600013F")]
	public virtual void Release()
	{
	}

	[Token(Token = "0x6000140")]
	protected Drawer()
	{
	}
}
