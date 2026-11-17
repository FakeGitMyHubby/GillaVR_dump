namespace System.IO.Enumeration;

public static class FileSystemName
{
	private static readonly char[] s_wildcardChars; //Field offset: 0x0
	private static readonly char[] s_simpleWildcardChars; //Field offset: 0x8

	private static FileSystemName() { }

	public static bool MatchesSimpleExpression(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase = null) { }

	public static bool MatchesWin32Expression(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase = null) { }

	private static bool MatchPattern(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase, bool useExtendedWildcards) { }

	public static string TranslateWin32Expression(string expression) { }

}

