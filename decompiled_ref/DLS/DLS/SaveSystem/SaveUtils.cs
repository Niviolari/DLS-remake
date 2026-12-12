using System.Collections.Generic;

namespace DLS.SaveSystem;

public static class SaveUtils
{
	private static readonly HashSet<char> ForbiddenChars;

	private static readonly string[] ReservedNames;

	public static bool ValidFileName(string name)
	{
		return false;
	}

	private static bool IsReservedFileName(string name)
	{
		return false;
	}

	public static bool NameContainsForbiddenChar(string name)
	{
		return false;
	}

	public static string EnsureUniqueFileName(string originalPath)
	{
		return null;
	}

	public static string EnsureUniqueDirectoryName(string path)
	{
		return null;
	}

	public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
	{
	}
}
