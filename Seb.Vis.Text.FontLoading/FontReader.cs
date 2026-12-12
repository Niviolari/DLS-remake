using System;
using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace Seb.Vis.Text.FontLoading;

[Token(Token = "0x200003C")]
public class FontReader : IDisposable
{
	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x10")]
	private readonly bool convertToLittleEndian;

	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x18")]
	public readonly BinaryReader reader;

	[Token(Token = "0x4000107")]
	[FieldOffset(Offset = "0x20")]
	public readonly Stream stream;

	[Token(Token = "0x4000108")]
	[FieldOffset(Offset = "0x28")]
	private readonly StringBuilder stringBuilder;

	[Token(Token = "0x4000109")]
	[FieldOffset(Offset = "0x30")]
	private bool _isDisposed;

	[Token(Token = "0x600011B")]
	[Address(RVA = "0x16E400", Offset = "0x16CE00", VA = "0x18016E400")]
	public FontReader(byte[] bytes)
	{
	}

	[Token(Token = "0x600011C")]
	[Address(RVA = "0x16DE50", Offset = "0x16C850", VA = "0x18016DE50", Slot = "4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x16E300", Offset = "0x16CD00", VA = "0x18016E300")]
	public void Skip16BitEntries(int num)
	{
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x16E360", Offset = "0x16CD60", VA = "0x18016E360")]
	public void SkipBytes(int numBytes)
	{
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x16DFF0", Offset = "0x16C9F0", VA = "0x18016DFF0")]
	public void GoTo(uint byteOffsetFromOrigin)
	{
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x16DF50", Offset = "0x16C950", VA = "0x18016DF50")]
	public void GoTo(int byteOffsetFromOrigin)
	{
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x16DFA0", Offset = "0x16C9A0", VA = "0x18016DFA0")]
	public void GoTo(long byteOffsetFromOrigin)
	{
	}

	[Token(Token = "0x6000122")]
	[Address(RVA = "0x16DF00", Offset = "0x16C900", VA = "0x18016DF00")]
	public uint GetLocation()
	{
		return default;
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x16E130", Offset = "0x16CB30", VA = "0x18016E130")]
	public string ReadString(int numBytes)
	{
		return null;
	}

	[Token(Token = "0x6000124")]
	[Address(RVA = "0x16E070", Offset = "0x16CA70", VA = "0x18016E070")]
	public double ReadFixedPoint2Dot14()
	{
		return default;
	}

	[Token(Token = "0x6000125")]
	[Address(RVA = "0x16E3E0", Offset = "0x16CDE0", VA = "0x18016E3E0")]
	public static double UInt16ToFixedPoint2Dot14(ushort raw)
	{
		return default;
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x16E040", Offset = "0x16CA40", VA = "0x18016E040")]
	public byte ReadByte()
	{
		return default;
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x16E100", Offset = "0x16CB00", VA = "0x18016E100")]
	public sbyte ReadSByte()
	{
		return default;
	}

	[Token(Token = "0x6000128")]
	[Address(RVA = "0x16E0C0", Offset = "0x16CAC0", VA = "0x18016E0C0")]
	public int ReadInt16()
	{
		return default;
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x16E280", Offset = "0x16CC80", VA = "0x18016E280")]
	public ushort ReadUInt16()
	{
		return default;
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x16E2C0", Offset = "0x16CCC0", VA = "0x18016E2C0")]
	public uint ReadUInt32()
	{
		return default;
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x16E3D0", Offset = "0x16CDD0", VA = "0x18016E3D0")]
	private static uint ToLittleEndian(uint bigEndianValue)
	{
		return default;
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x16E3C0", Offset = "0x16CDC0", VA = "0x18016E3C0")]
	private static ushort ToLittleEndian(ushort bigEndianValue)
	{
		return default;
	}

	[Token(Token = "0x600012D")]
	[Address(RVA = "0x16DEB0", Offset = "0x16C8B0", VA = "0x18016DEB0", Slot = "5")]
	protected virtual void Dispose(bool disposing)
	{
	}
}
