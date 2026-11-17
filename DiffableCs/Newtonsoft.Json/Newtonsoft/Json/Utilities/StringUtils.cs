namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class StringUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(0)]
		public string method; //Field offset: 0x10
		[Nullable(0)]
		public Type methodDeclaringType; //Field offset: 0x18

		public <>c__DisplayClass45_0() { }

		[NullableContext(0)]
		internal bool <IsMethodOverridden>b__0(MethodInfo info) { }

	}

	[NullableContext(0)]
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

	[Extension]
	public static bool EndsWith(string source, char value) { }

	[Extension]
	public static TSource ForgivingCaseSensitiveFind(IEnumerable<TSource> source, Func<TSource, string> valueSelector, string testValue) { }

	[Extension]
	public static string FormatWith(string format, IFormatProvider provider, object arg0) { }

	[Extension]
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1) { }

	[Extension]
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1, object arg2) { }

	[Extension]
	[NullableContext(2)]
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1, object arg2, object arg3) { }

	[Extension]
	private static string FormatWith(string format, IFormatProvider provider, object[] args) { }

	public static int IndexOf(string s, char c) { }

	public static bool IsHighSurrogate(char c) { }

	public static bool IsLowSurrogate(char c) { }

	[NullableContext(2)]
	public static bool IsNullOrEmpty(string value) { }

	public static bool IsWhiteSpace(string s) { }

	public static string Replace(string s, string oldValue, string newValue) { }

	[Extension]
	public static bool StartsWith(string source, char value) { }

	public static string ToCamelCase(string s) { }

	public static void ToCharAsUnicode(char c, char[] buffer) { }

	public static string ToKebabCase(string s) { }

	private static char ToLower(char c) { }

	private static string ToSeparatedCase(string s, char separator) { }

	public static string ToSnakeCase(string s) { }

	[Extension]
	public static string Trim(string s, int start, int length) { }

}

