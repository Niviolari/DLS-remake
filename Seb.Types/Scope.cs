using System.Collections.Generic;
using Il2CppDummyDll;

namespace Seb.Types;

[Token(Token = "0x2000004")]
public class Scope<T> where T : new()
{
	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x0")]
	private readonly Pool<T> pool;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x0")]
	private readonly Stack<T> stack;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x0")]
	private T current;

	[Token(Token = "0x17000011")]
	public bool IsInsideScope
	{
		[Token(Token = "0x6000026")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000012")]
	public T CurrentScope
	{
		[Token(Token = "0x6000027")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (T)null;
		}
	}

	[Token(Token = "0x6000028")]
	public T CreateScope()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000029")]
	public void ExitScope()
	{
	}

	[Token(Token = "0x600002A")]
	public bool TryGetCurrentScope(out T scope)
	{
		return default;
	}

	[Token(Token = "0x600002B")]
	public Scope()
	{
	}
}
