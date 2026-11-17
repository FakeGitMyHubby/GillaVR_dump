namespace System.IO;

internal static class PathInternal
{
	private static readonly bool s_isCaseSensitive; //Field offset: 0x0

	internal static bool IsCaseSensitive
	{
		 get { } //Length: 88
	}

	private static PathInternal() { }

	internal static bool EndsInDirectorySeparator(ReadOnlySpan<char> path) { }

	internal static bool get_IsCaseSensitive() { }

	private static bool GetIsCaseSensitive() { }

	internal static int GetRootLength(ReadOnlySpan<char> path) { }

	internal static bool IsDirectorySeparator(char c) { }

	public static bool IsPartiallyQualified(string path) { }

	internal static bool IsRoot(ReadOnlySpan<char> path) { }

	internal static bool StartsWithDirectorySeparator(ReadOnlySpan<char> path) { }

	internal static string TrimEndingDirectorySeparator(string path) { }

	internal static ReadOnlySpan<char> TrimEndingDirectorySeparator(ReadOnlySpan<char> path) { }

}

