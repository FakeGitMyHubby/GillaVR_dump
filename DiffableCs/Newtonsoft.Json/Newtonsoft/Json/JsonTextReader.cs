namespace Newtonsoft.Json;

public class JsonTextReader : JsonReader, KeyValuePair<Type, BehaviourList>
{
	private sealed class <>c__DisplayClass93_0
	{
		public IReferenceResolver value; //Field offset: 0x10

		public <>c__DisplayClass93_0() { }

		internal IReferenceResolver <set_ReferenceResolver>b__0() { }

	}

	private struct <DoReadAsBooleanAsync>d__40 : KeyValuePair<string, JToken>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable<bool>> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private BigInteger <i>5__2; //Field offset: 0x40
		private bool <isTrue>5__3; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x58

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoReadAsBytesAsync>d__42 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<byte[]> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private bool <isWrapped>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		private byte[] <data>5__3; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50
		private ConfiguredTaskAwaiter<byte[]> <>u__3; //Field offset: 0x60

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoReadAsDateTimeAsync>d__45 : KeyValuePair<string, JsonSchemaModel>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable<DateTime>> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoReadAsDateTimeOffsetAsync>d__47 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable<DateTimeOffset>> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoReadAsDecimalAsync>d__49 : KeyValuePair<string, JsonSchemaType>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable<decimal>> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoReadAsDoubleAsync>d__51 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable<double>> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoReadAsInt32Async>d__53 : KeyValuePair<string, object>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable<int>> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoReadAsStringAsync>d__55 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<string> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoReadAsync>d__3 : KeyValuePair<string, AxisType>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public Task<bool> task; //Field offset: 0x20
		public JsonTextReader <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <EatWhitespaceAsync>d__17 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <HandleNullAsync>d__35 : KeyValuePair<string, Command>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <MatchAndSetAsync>d__21 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public string value; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public JsonToken newToken; //Field offset: 0x38
		public object tokenValue; //Field offset: 0x40
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <MatchValueAsync>d__19 : KeyValuePair<string, Seen>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public string value; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <MatchValueWithTrailingSeparatorAsync>d__20 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public string value; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseCommentAsync>d__16 : KeyValuePair<string, JsonValue>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public bool setToken; //Field offset: 0x30
		private bool <singlelineComment>5__2; //Field offset: 0x31
		private int <initialPosition>5__3; //Field offset: 0x34
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<int> <>u__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__3; //Field offset: 0x58

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseConstructorAsync>d__25 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private int <initialPosition>5__2; //Field offset: 0x40
		private int <endPosition>5__3; //Field offset: 0x44
		private string <constructorName>5__4; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50
		private ConfiguredTaskAwaiter<int> <>u__3; //Field offset: 0x60

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseNumberAsync>d__29 : KeyValuePair<string, ActionType>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public ReadType readType; //Field offset: 0x30
		private char <firstChar>5__2; //Field offset: 0x34
		private int <initialPosition>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseNumberNaNAsync>d__26 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		public ReadType readType; //Field offset: 0x20
		public JsonTextReader <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ReadType <>7__wrap1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseNumberNegativeInfinityAsync>d__28 : KeyValuePair<StylePropertyId, string>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		public ReadType readType; //Field offset: 0x20
		public JsonTextReader <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ReadType <>7__wrap1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseNumberPositiveInfinityAsync>d__27 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		public ReadType readType; //Field offset: 0x20
		public JsonTextReader <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ReadType <>7__wrap1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseObjectAsync>d__15 : KeyValuePair<StylePropertyId, UsageHints>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter<bool> <>u__3; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParsePostValueAsync>d__4 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public bool ignoreComments; //Field offset: 0x30
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParsePropertyAsync>d__31 : KeyValuePair<StylePropertyId, Values>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private char <quoteChar>5__2; //Field offset: 0x30
		private string <propertyName>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseStringAsync>d__18 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public JsonTextReader <>4__this; //Field offset: 0x28
		public char quote; //Field offset: 0x30
		public ReadType readType; //Field offset: 0x34
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseUnicodeAsync>d__12 : KeyValuePair<TerrainTileCoord, __Canon>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<char> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseUnquotedPropertyAsync>d__33 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private int <initialPosition>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ParseValueAsync>d__8 : KeyValuePair<Tick, double>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter<bool> <>u__3; //Field offset: 0x50
		private ConfiguredTaskAwaiter<object> <>u__4; //Field offset: 0x60

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ProcessCarriageReturnAsync>d__11 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task<bool> task; //Field offset: 0x20
		public JsonTextReader <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadCharsAsync>d__14 : KeyValuePair<Tick, __Canon>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public int relativePosition; //Field offset: 0x28
		public bool append; //Field offset: 0x2C
		public CancellationToken cancellationToken; //Field offset: 0x30
		private int <charsRequired>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadDataAsync>d__7 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public bool append; //Field offset: 0x28
		public int charsRequired; //Field offset: 0x2C
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadFinishedAsync>d__36 : KeyValuePair<Type, PrimitiveTypeCode>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadFromFinishedAsync>d__5 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadIntoWrappedTypeObjectAsync>d__43 : KeyValuePair<Type, ReadType>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadNullCharAsync>d__34 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadNumberIntoBufferAsync>d__32 : KeyValuePair<Type, XmlRootAttribute>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private int <charPos>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadNumberValueAsync>d__38 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public ReadType readType; //Field offset: 0x30
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter<object> <>u__3; //Field offset: 0x58

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadStringIntoBufferAsync>d__9 : KeyValuePair<Type, SetDelegate>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public char quote; //Field offset: 0x30
		private int <charPos>5__2; //Field offset: 0x34
		private int <initialPosition>5__3; //Field offset: 0x38
		private int <lastWritePosition>5__4; //Field offset: 0x3C
		private int <escapeStartPos>5__5; //Field offset: 0x40
		private char <writeChar>5__6; //Field offset: 0x44
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x48
		private ConfiguredTaskAwaiter<bool> <>u__2; //Field offset: 0x58
		private ConfiguredTaskAwaiter<char> <>u__3; //Field offset: 0x68
		private bool <anotherHighSurrogate>5__7; //Field offset: 0x78
		private char <highSurrogate>5__8; //Field offset: 0x7A
		private ConfiguredTaskAwaiter <>u__4; //Field offset: 0x80

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const char UnicodeReplacementChar = null; //Field offset: 0x0
	private const int MaximumJavascriptIntegerCharacterLength = null; //Field offset: 0x0
	private const int LargeBufferLength = null; //Field offset: 0x0
	private readonly bool _safeAsync; //Field offset: 0x72
	private readonly TextReader _reader; //Field offset: 0x78
	private char[] _chars; //Field offset: 0x80
	private int _charsUsed; //Field offset: 0x88
	private int _charPos; //Field offset: 0x8C
	private int _lineStartPos; //Field offset: 0x90
	private int _lineNumber; //Field offset: 0x94
	private bool _isEndOfFile; //Field offset: 0x98
	private StringBuffer _stringBuffer; //Field offset: 0xA0
	private StringReference _stringReference; //Field offset: 0xB0
	private IArrayPool<char> _arrayPool; //Field offset: 0xC0
	private JsonNameTable <PropertyNameTable>k__BackingField; //Field offset: 0xC8

	public IArrayPool<char> ArrayPool
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public int LineNumber
	{
		 get { } //Length: 76
	}

	public int LinePosition
	{
		 get { } //Length: 12
	}

	public JsonNameTable PropertyNameTable
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonTextReader(TextReader reader) { }

	private static object BigIntegerParse(string number, CultureInfo culture) { }

	private static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count) { }

	private void ClearRecentString() { }

	public override void Close() { }

	private char ConvertUnicode(bool enoughChars) { }

	private JsonReaderException CreateUnexpectedCharacterException(char c) { }

	internal Task<Nullable<bool>> DoReadAsBooleanAsync(CancellationToken cancellationToken) { }

	internal Task<byte[]> DoReadAsBytesAsync(CancellationToken cancellationToken) { }

	internal Task<Nullable<DateTime>> DoReadAsDateTimeAsync(CancellationToken cancellationToken) { }

	internal Task<Nullable<DateTimeOffset>> DoReadAsDateTimeOffsetAsync(CancellationToken cancellationToken) { }

	internal Task<Nullable<decimal>> DoReadAsDecimalAsync(CancellationToken cancellationToken) { }

	internal Task<Nullable<double>> DoReadAsDoubleAsync(CancellationToken cancellationToken) { }

	internal Task<Nullable<int>> DoReadAsInt32Async(CancellationToken cancellationToken) { }

	internal Task<string> DoReadAsStringAsync(CancellationToken cancellationToken) { }

	private Task<bool> DoReadAsync(Task<bool> task, CancellationToken cancellationToken) { }

	internal Task<bool> DoReadAsync(CancellationToken cancellationToken) { }

	private void EatWhitespace() { }

	private Task EatWhitespaceAsync(CancellationToken cancellationToken) { }

	private void EndComment(bool setToken, int initialPosition, int endPosition) { }

	private void EnsureBuffer() { }

	private void EnsureBufferNotEmpty() { }

	private bool EnsureChars(int relativePosition, bool append) { }

	private Task<bool> EnsureCharsAsync(int relativePosition, bool append, CancellationToken cancellationToken) { }

	private object FinishReadQuotedNumber(ReadType readType) { }

	private object FinishReadQuotedStringValue(ReadType readType) { }

	private void FinishReadStringIntoBuffer(int charPos, int initialPosition, int lastWritePosition) { }

	public IArrayPool<char> get_ArrayPool() { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	public JsonNameTable get_PropertyNameTable() { }

	private void HandleNull() { }

	private Task HandleNullAsync(CancellationToken cancellationToken) { }

	public bool HasLineInfo() { }

	private bool IsSeparator(char c) { }

	private Task MatchAndSetAsync(string value, JsonToken newToken, object tokenValue, CancellationToken cancellationToken) { }

	private bool MatchValue(bool enoughChars, string value) { }

	private bool MatchValue(string value) { }

	private Task<bool> MatchValueAsync(string value, CancellationToken cancellationToken) { }

	private bool MatchValueWithTrailingSeparator(string value) { }

	private Task<bool> MatchValueWithTrailingSeparatorAsync(string value, CancellationToken cancellationToken) { }

	private void OnNewLine(int pos) { }

	private void ParseComment(bool setToken) { }

	private Task ParseCommentAsync(bool setToken, CancellationToken cancellationToken) { }

	private void ParseConstructor() { }

	private Task ParseConstructorAsync(CancellationToken cancellationToken) { }

	private void ParseFalse() { }

	private Task ParseFalseAsync(CancellationToken cancellationToken) { }

	private void ParseNull() { }

	private Task ParseNullAsync(CancellationToken cancellationToken) { }

	private void ParseNumber(ReadType readType) { }

	private Task ParseNumberAsync(ReadType readType, CancellationToken cancellationToken) { }

	private object ParseNumberNaN(ReadType readType) { }

	private object ParseNumberNaN(ReadType readType, bool matched) { }

	private Task<object> ParseNumberNaNAsync(ReadType readType, CancellationToken cancellationToken) { }

	private object ParseNumberNegativeInfinity(ReadType readType, bool matched) { }

	private object ParseNumberNegativeInfinity(ReadType readType) { }

	private Task<object> ParseNumberNegativeInfinityAsync(ReadType readType, CancellationToken cancellationToken) { }

	private object ParseNumberPositiveInfinity(ReadType readType) { }

	private object ParseNumberPositiveInfinity(ReadType readType, bool matched) { }

	private Task<object> ParseNumberPositiveInfinityAsync(ReadType readType, CancellationToken cancellationToken) { }

	private bool ParseObject() { }

	private Task<bool> ParseObjectAsync(CancellationToken cancellationToken) { }

	private bool ParsePostValue(bool ignoreComments) { }

	private Task<bool> ParsePostValueAsync(bool ignoreComments, CancellationToken cancellationToken) { }

	private bool ParseProperty() { }

	private Task<bool> ParsePropertyAsync(CancellationToken cancellationToken) { }

	private void ParseReadNumber(ReadType readType, char firstChar, int initialPosition) { }

	private void ParseReadString(char quote, ReadType readType) { }

	private void ParseString(char quote, ReadType readType) { }

	private Task ParseStringAsync(char quote, ReadType readType, CancellationToken cancellationToken) { }

	private void ParseTrue() { }

	private Task ParseTrueAsync(CancellationToken cancellationToken) { }

	private void ParseUndefined() { }

	private Task ParseUndefinedAsync(CancellationToken cancellationToken) { }

	private char ParseUnicode() { }

	private Task<char> ParseUnicodeAsync(CancellationToken cancellationToken) { }

	private void ParseUnquotedProperty() { }

	private Task ParseUnquotedPropertyAsync(CancellationToken cancellationToken) { }

	private bool ParseValue() { }

	private Task<bool> ParseValueAsync(CancellationToken cancellationToken) { }

	private void PrepareBufferForReadData(bool append, int charsRequired) { }

	private void ProcessCarriageReturn(bool append) { }

	private Task ProcessCarriageReturnAsync(Task<bool> task) { }

	private Task ProcessCarriageReturnAsync(bool append, CancellationToken cancellationToken) { }

	private void ProcessLineFeed() { }

	private void ProcessValueComma() { }

	public override bool Read() { }

	public override Nullable<bool> ReadAsBoolean() { }

	public override Task<Nullable<bool>> ReadAsBooleanAsync(CancellationToken cancellationToken = null) { }

	public override byte[] ReadAsBytes() { }

	public override Task<byte[]> ReadAsBytesAsync(CancellationToken cancellationToken = null) { }

	public override Nullable<DateTime> ReadAsDateTime() { }

	public override Task<Nullable<DateTime>> ReadAsDateTimeAsync(CancellationToken cancellationToken = null) { }

	public override Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	public override Task<Nullable<DateTimeOffset>> ReadAsDateTimeOffsetAsync(CancellationToken cancellationToken = null) { }

	public override Nullable<decimal> ReadAsDecimal() { }

	public override Task<Nullable<decimal>> ReadAsDecimalAsync(CancellationToken cancellationToken = null) { }

	public override Nullable<double> ReadAsDouble() { }

	public override Task<Nullable<double>> ReadAsDoubleAsync(CancellationToken cancellationToken = null) { }

	public override Nullable<int> ReadAsInt32() { }

	public override Task<Nullable<int>> ReadAsInt32Async(CancellationToken cancellationToken = null) { }

	public override string ReadAsString() { }

	public override Task<string> ReadAsStringAsync(CancellationToken cancellationToken = null) { }

	public override Task<bool> ReadAsync(CancellationToken cancellationToken = null) { }

	private bool ReadChars(int relativePosition, bool append) { }

	private Task<bool> ReadCharsAsync(int relativePosition, bool append, CancellationToken cancellationToken) { }

	private int ReadData(bool append) { }

	private int ReadData(bool append, int charsRequired) { }

	private Task<int> ReadDataAsync(bool append, CancellationToken cancellationToken) { }

	private Task<int> ReadDataAsync(bool append, int charsRequired, CancellationToken cancellationToken) { }

	private void ReadFinished() { }

	private Task ReadFinishedAsync(CancellationToken cancellationToken) { }

	private Task<bool> ReadFromFinishedAsync(CancellationToken cancellationToken) { }

	private Task ReadIntoWrappedTypeObjectAsync(CancellationToken cancellationToken) { }

	private bool ReadNullChar() { }

	private Task<bool> ReadNullCharAsync(CancellationToken cancellationToken) { }

	private bool ReadNumberCharIntoBuffer(char currentChar, int charPos) { }

	private void ReadNumberIntoBuffer() { }

	private Task ReadNumberIntoBufferAsync(CancellationToken cancellationToken) { }

	private object ReadNumberValue(ReadType readType) { }

	private Task<object> ReadNumberValueAsync(ReadType readType, CancellationToken cancellationToken) { }

	private void ReadStringIntoBuffer(char quote) { }

	private Task ReadStringIntoBufferAsync(char quote, CancellationToken cancellationToken) { }

	private object ReadStringValue(ReadType readType) { }

	private Task<object> ReadStringValueAsync(ReadType readType, CancellationToken cancellationToken) { }

	private bool ReadUnquotedPropertyReportIfDone(char currentChar, int initialPosition) { }

	public void set_ArrayPool(IArrayPool<char> value) { }

	public void set_PropertyNameTable(JsonNameTable value) { }

	private void SetNewLine(bool hasNextChar) { }

	private void ShiftBufferIfNeeded() { }

	private JsonReaderException ThrowReaderError(string message, Exception ex = null) { }

	private bool ValidIdentifierChar(char value) { }

	private void WriteCharToBuffer(char writeChar, int lastWritePosition, int writeToPosition) { }

}

