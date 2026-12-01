namespace Newtonsoft.Json.Utilities;

internal static class StringUtils
{
	private sealed class <>c__DisplayClass45_0
	{
		public string method; //Field offset: 0x10
		public Type methodDeclaringType; //Field offset: 0x18

		public <>c__DisplayClass45_0() { }

		internal bool <IsMethodOverridden>b__0(MethodInfo info) { }

	}

	private enum SeparatedCaseState : int
	{
		Start = null,
		Lower = null,
		Upper = null,
		NewWord = null,
	}

	public const string CarriageReturnLineFeed = null; //Field offset: 0x0
	public const string Empty = null; //Field offset: 0x0
	public const char CarriageReturn = null; //Field offset: 0x0
	public const char LineFeed = null; //Field offset: 0x0
	public const char Tab = null; //Field offset: 0x0

	public static StringWriter CreateStringWriter(int capacity) { }

	public static bool EndsWith(string source, char value) { }

	public static T ForgivingCaseSensitiveFind(IEnumerable<T> source, Func<T, string> valueSelector, string testValue) { }

	public static string FormatWith(string format, IFormatProvider provider, object arg0) { }

	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1) { }

	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1, object arg2) { }

	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1, object arg2, object arg3) { }

	private static string FormatWith(string format, IFormatProvider provider, object[] args) { }

	public static int IndexOf(string s, char c) { }

	public static bool IsHighSurrogate(char c) { }

	public static bool IsLowSurrogate(char c) { }

	public static bool IsNullOrEmpty(string value) { }

	public static bool IsWhiteSpace(string s) { }

	public static string Replace(string s, string oldValue, string newValue) { }

	public static bool StartsWith(string source, char value) { }

	public static string ToCamelCase(string s) { }

	public static void ToCharAsUnicode(char c, char[] buffer) { }

	public static string ToKebabCase(string s) { }

	private static char ToLower(char c) { }

	private static string ToSeparatedCase(string s, char separator) { }

	public static string ToSnakeCase(string s) { }

	public static string Trim(string s, int start, int length) { }

}

