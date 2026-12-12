using Il2CppDummyDll;

namespace Seb.Helpers;

[Token(Token = "0x2000056")]
public static class StringHelper
{
	[Token(Token = "0x4000175")]
	[FieldOffset(Offset = "0x0")]
	private static readonly string[] newLineStrings;

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x1839A0", Offset = "0x1823A0", VA = "0x1801839A0")]
	public static string[] SplitByLine(string text, bool removeEmptyEntries = false)
	{
		return null;
	}

	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x1835E0", Offset = "0x181FE0", VA = "0x1801835E0")]
	public static string CreateBinaryString(uint value, bool removeLeadingZeroes = false)
	{
		return null;
	}

	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x183870", Offset = "0x182270", VA = "0x180183870")]
	public static int CreateIntegerStringNonAlloc(char[] charArray, int value)
	{
		return default;
	}

	[Token(Token = "0x60001AB")]
	[Address(RVA = "0x183750", Offset = "0x182150", VA = "0x180183750")]
	public static int CreateHexStringNonAlloc(char[] charArray, int value, bool upperCase = true)
	{
		return default;
	}
}
