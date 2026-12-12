using Il2CppDummyDll;

namespace Seb.Vis.Text.Demo;

[Token(Token = "0x200003E")]
public static class FontExampleLibrary
{
	[Token(Token = "0x200003F")]
	public enum TypeFace
	{
		[Token(Token = "0x4000111")]
		JetBrainsMono,
		[Token(Token = "0x4000112")]
		MapleMono,
		[Token(Token = "0x4000113")]
		FiraCode,
		[Token(Token = "0x4000114")]
		OpenSans,
		[Token(Token = "0x4000115")]
		LibreBaskerville,
		[Token(Token = "0x4000116")]
		RobotoSlab,
		[Token(Token = "0x4000117")]
		Shrikhand,
		[Token(Token = "0x4000118")]
		Pacifico,
		[Token(Token = "0x4000119")]
		Cakecafe,
		[Token(Token = "0x400011A")]
		Pixelify,
		[Token(Token = "0x400011B")]
		PermanentMarker,
		[Token(Token = "0x400011C")]
		Nicolast
	}

	[Token(Token = "0x2000040")]
	public enum Variant
	{
		[Token(Token = "0x400011E")]
		Regular,
		[Token(Token = "0x400011F")]
		Bold
	}

	[Token(Token = "0x2000041")]
	public struct Entry
	{
		[Token(Token = "0x4000120")]
		[FieldOffset(Offset = "0x0")]
		public TypeFace TypeFace;

		[Token(Token = "0x4000121")]
		[FieldOffset(Offset = "0x8")]
		public string PathRegular;

		[Token(Token = "0x4000122")]
		[FieldOffset(Offset = "0x10")]
		public string PathBold;

		[Token(Token = "0x6000133")]
		[Address(RVA = "0x16A0B0", Offset = "0x168AB0", VA = "0x18016A0B0")]
		public Entry(TypeFace typeFace, string directory, string nameRegular, string nameBold)
		{
		}
	}

	[Token(Token = "0x400010F")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Entry[] entries;
}
