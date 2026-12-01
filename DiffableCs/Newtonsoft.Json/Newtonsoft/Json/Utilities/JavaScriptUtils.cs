namespace Newtonsoft.Json.Utilities;

internal static class JavaScriptUtils
{
	private sealed class <>c__DisplayClass25_0
	{
		public string name; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal bool <TryBuildImmutableForDictionaryContract>b__0(ImmutableCollectionTypeInfo d) { }

	}

	private struct <WriteCharAsync>d__14 : KeyValuePair<__Canon, ValueTuple<__Canon, int>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public TextWriter writer; //Field offset: 0x28
		public char c; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteDefinitelyEscapedJavaScriptStringWithoutDelimitersAsync>d__16 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public char[] writeBuffer; //Field offset: 0x20
		public int lastWritePosition; //Field offset: 0x28
		public JsonTextWriter client; //Field offset: 0x30
		public string s; //Field offset: 0x38
		public TextWriter writer; //Field offset: 0x40
		public CancellationToken cancellationToken; //Field offset: 0x48
		public bool[] charEscapeFlags; //Field offset: 0x50
		public StringEscapeHandling stringEscapeHandling; //Field offset: 0x58
		private bool <isEscapedUnicodeText>5__2; //Field offset: 0x5C
		private string <escapedValue>5__3; //Field offset: 0x60
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x68
		private int <i>5__4; //Field offset: 0x78

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal static readonly bool[] SingleQuoteCharEscapeFlags; //Field offset: 0x0
	private const int UnicodeTextLength = null; //Field offset: 0x0
	private const string EscapedUnicodeText = null; //Field offset: 0x0
	internal static readonly bool[] DoubleQuoteCharEscapeFlags; //Field offset: 0x8
	internal static readonly bool[] HtmlCharEscapeFlags; //Field offset: 0x10

	private static JavaScriptUtils() { }

	private static int FirstCharToEscape(string s, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling) { }

	public static bool[] GetCharEscapeFlags(StringEscapeHandling stringEscapeHandling, char quoteChar) { }

	public static bool ShouldEscapeJavaScriptString(string s, bool[] charEscapeFlags) { }

	public static string ToEscapedJavaScriptString(string value, char delimiter, bool appendDelimiters, StringEscapeHandling stringEscapeHandling) { }

	private static bool TryGetDateConstructorValue(JsonReader reader, out Nullable<long> integer, out string errorMessage) { }

	public static bool TryGetDateFromConstructorJson(JsonReader reader, out DateTime dateTime, out string errorMessage) { }

	public static Task WriteCharAsync(Task task, TextWriter writer, char c, CancellationToken cancellationToken) { }

	private static Task WriteDefinitelyEscapedJavaScriptStringWithoutDelimitersAsync(TextWriter writer, string s, int lastWritePosition, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, JsonTextWriter client, char[] writeBuffer, CancellationToken cancellationToken) { }

	public static void WriteEscapedJavaScriptString(TextWriter writer, string s, char delimiter, bool appendDelimiters, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, IArrayPool<char> bufferPool, ref char[] writeBuffer) { }

	public static Task WriteEscapedJavaScriptStringAsync(TextWriter writer, string s, char delimiter, bool appendDelimiters, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, JsonTextWriter client, char[] writeBuffer, CancellationToken cancellationToken = null) { }

	private static Task WriteEscapedJavaScriptStringWithDelimitersAsync(TextWriter writer, string s, char delimiter, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, JsonTextWriter client, char[] writeBuffer, CancellationToken cancellationToken) { }

	private static Task WriteEscapedJavaScriptStringWithDelimitersAsync(Task task, TextWriter writer, string s, char delimiter, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, JsonTextWriter client, char[] writeBuffer, CancellationToken cancellationToken) { }

	private static Task WriteEscapedJavaScriptStringWithoutDelimitersAsync(TextWriter writer, string s, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, JsonTextWriter client, char[] writeBuffer, CancellationToken cancellationToken) { }

}

