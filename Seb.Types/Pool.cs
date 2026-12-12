using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Seb.Types;

[Token(Token = "0x2000003")]
public class Pool<T> where T : new()
{
	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x0")]
	private readonly Queue<T> available;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x0")]
	private readonly Func<T> creator;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x0")]
	private readonly HashSet<T> inUse;

	[Token(Token = "0x600001E")]
	public Pool()
	{
	}

	[Token(Token = "0x600001F")]
	public Pool(Func<T> creator)
	{
	}

	[Token(Token = "0x6000020")]
	public bool HasAvailable()
	{
		return default;
	}

	[Token(Token = "0x6000021")]
	public T GetNextAvailable()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000022")]
	public T PurgeNextAvailable()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000023")]
	public T GetNextAvailableOrCreate()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000024")]
	public void Return(T item)
	{
	}

	[Token(Token = "0x6000025")]
	public void ReturnAll()
	{
	}
}
