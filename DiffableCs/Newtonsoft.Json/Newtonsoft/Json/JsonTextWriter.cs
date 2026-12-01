namespace Newtonsoft.Json;

public class JsonTextWriter : JsonWriter
{
	private struct <CloseBufferAndWriterAsync>d__9 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoCloseAsync>d__8 : KeyValuePair<uint, SimpleTuple<__Canon, Edge>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteCommentAsync>d__115 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public string text; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWritePropertyNameAsync>d__30 : KeyValuePair<uint, SimpleTuple<__Canon, int>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JsonTextWriter <>4__this; //Field offset: 0x28
		public string name; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWritePropertyNameAsync>d__32 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public string name; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public bool escape; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteRawValueAsync>d__121 : KeyValuePair<uint, SimpleTuple<__Canon, __Canon>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JsonTextWriter <>4__this; //Field offset: 0x28
		public string json; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteStartArrayAsync>d__35 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JsonTextWriter <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteStartConstructorAsync>d__40 : KeyValuePair<uint, ValueTuple<__Canon, __Canon>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public string name; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteStartObjectAsync>d__38 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JsonTextWriter <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteUndefinedAsync>d__43 : KeyValuePair<uint, GlyphPairAdjustmentRecord>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JsonTextWriter <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteValueAsync>d__60 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public DateTime value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteValueAsync>d__64 : KeyValuePair<uint, int>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public DateTimeOffset value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteValueAsync>d__78 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public Guid value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteValueAsync>d__97 : KeyValuePair<uint, MarkToBaseAdjustmentRecord>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public string value; //Field offset: 0x28
		public JsonTextWriter <>4__this; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <DoWriteValueAsync>d__99 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public TimeSpan value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadStringValueAsync>d__37 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public ReadType readType; //Field offset: 0x30
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		private string <expected>5__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50
		private ConfiguredTaskAwaiter<object> <>u__3; //Field offset: 0x60

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteIndentAsync>d__13 : KeyValuePair<uint, MarkToMarkAdjustmentRecord>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public int newLineLen; //Field offset: 0x28
		public int currentIndentCount; //Field offset: 0x2C
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteIntegerValueAsync>d__24 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JsonTextWriter <>4__this; //Field offset: 0x28
		public ulong uvalue; //Field offset: 0x30
		public bool negative; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteValueInternalAsync>d__15 : KeyValuePair<uint, MarkToMarkAdjustmentRecord>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JsonTextWriter <>4__this; //Field offset: 0x28
		public string value; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteValueNonNullAsync>d__54 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonTextWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public byte[] value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int IndentCharBufferSize = null; //Field offset: 0x0
	private readonly bool _safeAsync; //Field offset: 0x60
	private readonly TextWriter _writer; //Field offset: 0x68
	private Base64Encoder _base64Encoder; //Field offset: 0x70
	private char _indentChar; //Field offset: 0x78
	private int _indentation; //Field offset: 0x7C
	private char _quoteChar; //Field offset: 0x80
	private bool _quoteName; //Field offset: 0x82
	private bool[] _charEscapeFlags; //Field offset: 0x88
	private char[] _writeBuffer; //Field offset: 0x90
	private IArrayPool<char> _arrayPool; //Field offset: 0x98
	private char[] _indentChars; //Field offset: 0xA0

	public IArrayPool<char> ArrayPool
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	private Base64Encoder Base64Encoder
	{
		 get { } //Length: 132
	}

	public int Indentation
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public char IndentChar
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public char QuoteChar
	{
		 get { } //Length: 8
		 set { } //Length: 104
	}

	public bool QuoteName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonTextWriter(TextWriter textWriter) { }

	public override void Close() { }

	public override Task CloseAsync(CancellationToken cancellationToken = null) { }

	private void CloseBufferAndWriter() { }

	private Task CloseBufferAndWriterAsync() { }

	internal Task DoCloseAsync(CancellationToken cancellationToken) { }

	internal Task DoFlushAsync(CancellationToken cancellationToken) { }

	internal Task DoWriteCommentAsync(string text, CancellationToken cancellationToken) { }

	internal Task DoWriteEndAsync(JsonToken token, CancellationToken cancellationToken) { }

	internal Task DoWriteIndentAsync(CancellationToken cancellationToken) { }

	internal Task DoWriteIndentSpaceAsync(CancellationToken cancellationToken) { }

	internal Task DoWriteNullAsync(CancellationToken cancellationToken) { }

	internal Task DoWritePropertyNameAsync(string name, CancellationToken cancellationToken) { }

	internal Task DoWritePropertyNameAsync(string name, bool escape, CancellationToken cancellationToken) { }

	private Task DoWritePropertyNameAsync(Task task, string name, CancellationToken cancellationToken) { }

	internal Task DoWriteRawAsync(string json, CancellationToken cancellationToken) { }

	private Task DoWriteRawValueAsync(Task task, string json, CancellationToken cancellationToken) { }

	internal Task DoWriteRawValueAsync(string json, CancellationToken cancellationToken) { }

	internal Task DoWriteStartArrayAsync(Task task, CancellationToken cancellationToken) { }

	internal Task DoWriteStartArrayAsync(CancellationToken cancellationToken) { }

	internal Task DoWriteStartConstructorAsync(string name, CancellationToken cancellationToken) { }

	internal Task DoWriteStartObjectAsync(Task task, CancellationToken cancellationToken) { }

	internal Task DoWriteStartObjectAsync(CancellationToken cancellationToken) { }

	private Task DoWriteUndefinedAsync(Task task, CancellationToken cancellationToken) { }

	internal Task DoWriteUndefinedAsync(CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(decimal value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<decimal> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(bool value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(DateTimeOffset value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<bool> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Guid value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<DateTime> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(DateTime value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<byte> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<DateTimeOffset> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<short> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(string value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<int> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<ushort> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<ulong> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<Guid> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<TimeSpan> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<uint> value, CancellationToken cancellationToken) { }

	private Task DoWriteValueAsync(Task task, string value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<char> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<sbyte> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(Nullable<long> value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(TimeSpan value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueAsync(char value, CancellationToken cancellationToken) { }

	internal Task DoWriteValueDelimiterAsync(CancellationToken cancellationToken) { }

	internal Task DoWriteWhitespaceAsync(string ws, CancellationToken cancellationToken) { }

	internal char[] EnsureWriteBuffer(int length, int copyTo) { }

	private void EnsureWriteBuffer() { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken = null) { }

	public IArrayPool<char> get_ArrayPool() { }

	private Base64Encoder get_Base64Encoder() { }

	public int get_Indentation() { }

	public char get_IndentChar() { }

	public char get_QuoteChar() { }

	public bool get_QuoteName() { }

	internal override void OnStringEscapeHandlingChanged() { }

	public void set_ArrayPool(IArrayPool<char> value) { }

	public void set_Indentation(int value) { }

	public void set_IndentChar(char value) { }

	public void set_QuoteChar(char value) { }

	public void set_QuoteName(bool value) { }

	private int SetIndentChars() { }

	private void UpdateCharEscapeFlags() { }

	public override void WriteComment(string text) { }

	public override Task WriteCommentAsync(string text, CancellationToken cancellationToken = null) { }

	private Task WriteDigitsAsync(ulong uvalue, bool negative, CancellationToken cancellationToken) { }

	protected override void WriteEnd(JsonToken token) { }

	public override Task WriteEndArrayAsync(CancellationToken cancellationToken = null) { }

	public override Task WriteEndAsync(CancellationToken cancellationToken = null) { }

	protected override Task WriteEndAsync(JsonToken token, CancellationToken cancellationToken) { }

	public override Task WriteEndConstructorAsync(CancellationToken cancellationToken = null) { }

	public override Task WriteEndObjectAsync(CancellationToken cancellationToken = null) { }

	private void WriteEscapedString(string value, bool quote) { }

	private Task WriteEscapedStringAsync(string value, bool quote, CancellationToken cancellationToken) { }

	protected override void WriteIndent() { }

	private Task WriteIndentAsync(int currentIndentCount, int newLineLen, CancellationToken cancellationToken) { }

	protected override Task WriteIndentAsync(CancellationToken cancellationToken) { }

	protected override void WriteIndentSpace() { }

	protected override Task WriteIndentSpaceAsync(CancellationToken cancellationToken) { }

	private void WriteIntegerValue(int value) { }

	private void WriteIntegerValue(ulong value, bool negative) { }

	private void WriteIntegerValue(uint value, bool negative) { }

	private void WriteIntegerValue(long value) { }

	internal Task WriteIntegerValueAsync(ulong uvalue, CancellationToken cancellationToken) { }

	private Task WriteIntegerValueAsync(ulong uvalue, bool negative, CancellationToken cancellationToken) { }

	private Task WriteIntegerValueAsync(Task task, ulong uvalue, bool negative, CancellationToken cancellationToken) { }

	internal Task WriteIntegerValueAsync(long value, CancellationToken cancellationToken) { }

	public override void WriteNull() { }

	public override Task WriteNullAsync(CancellationToken cancellationToken = null) { }

	private int WriteNumberToBuffer(ulong value, bool negative) { }

	private int WriteNumberToBuffer(uint value, bool negative) { }

	public override void WritePropertyName(string name) { }

	public override void WritePropertyName(string name, bool escape) { }

	public override Task WritePropertyNameAsync(string name, CancellationToken cancellationToken = null) { }

	public override Task WritePropertyNameAsync(string name, bool escape, CancellationToken cancellationToken = null) { }

	public override void WriteRaw(string json) { }

	public override Task WriteRawAsync(string json, CancellationToken cancellationToken = null) { }

	public override Task WriteRawValueAsync(string json, CancellationToken cancellationToken = null) { }

	public override void WriteStartArray() { }

	public override Task WriteStartArrayAsync(CancellationToken cancellationToken = null) { }

	public override void WriteStartConstructor(string name) { }

	public override Task WriteStartConstructorAsync(string name, CancellationToken cancellationToken = null) { }

	public override void WriteStartObject() { }

	public override Task WriteStartObjectAsync(CancellationToken cancellationToken = null) { }

	public override void WriteUndefined() { }

	public override Task WriteUndefinedAsync(CancellationToken cancellationToken = null) { }

	public override void WriteValue(Guid value) { }

	public override void WriteValue(DateTimeOffset value) { }

	public override void WriteValue(byte[] value) { }

	public override void WriteValue(object value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteValue(decimal value) { }

	public override void WriteValue(string value) { }

	public override void WriteValue(int value) { }

	public override void WriteValue(uint value) { }

	public override void WriteValue(sbyte value) { }

	public override void WriteValue(byte value) { }

	public override void WriteValue(long value) { }

	public override void WriteValue(ulong value) { }

	public override void WriteValue(float value) { }

	public override void WriteValue(char value) { }

	public override void WriteValue(ushort value) { }

	public override void WriteValue(Nullable<float> value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(Nullable<double> value) { }

	public override void WriteValue(short value) { }

	public override void WriteValue(bool value) { }

	public override void WriteValue(Uri value) { }

	public override void WriteValue(TimeSpan value) { }

	public override Task WriteValueAsync(Nullable<decimal> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(long value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<long> value, CancellationToken cancellationToken = null) { }

	internal Task WriteValueAsync(BigInteger value, CancellationToken cancellationToken) { }

	public override Task WriteValueAsync(Nullable<ushort> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(ushort value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(object value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(sbyte value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<int> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Uri value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<ulong> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(ulong value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<uint> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(uint value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(short value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<TimeSpan> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<char> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<short> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<sbyte> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(double value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(char value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(int value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(decimal value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(bool value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(string value, CancellationToken cancellationToken = null) { }

	internal Task WriteValueAsync(double value, bool nullable, CancellationToken cancellationToken) { }

	public override Task WriteValueAsync(Nullable<double> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<DateTimeOffset> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(float value, CancellationToken cancellationToken = null) { }

	internal Task WriteValueAsync(float value, bool nullable, CancellationToken cancellationToken) { }

	public override Task WriteValueAsync(byte[] value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<bool> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(byte value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<DateTime> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<byte> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<float> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(DateTime value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Guid value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(Nullable<Guid> value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(DateTimeOffset value, CancellationToken cancellationToken = null) { }

	public override Task WriteValueAsync(TimeSpan value, CancellationToken cancellationToken = null) { }

	protected override void WriteValueDelimiter() { }

	protected override Task WriteValueDelimiterAsync(CancellationToken cancellationToken) { }

	private void WriteValueInternal(string value, JsonToken token) { }

	private Task WriteValueInternalAsync(JsonToken token, string value, CancellationToken cancellationToken) { }

	private Task WriteValueInternalAsync(Task task, string value, CancellationToken cancellationToken) { }

	internal Task WriteValueNonNullAsync(byte[] value, CancellationToken cancellationToken) { }

	internal Task WriteValueNotNullAsync(Task task, Uri value, CancellationToken cancellationToken) { }

	internal Task WriteValueNotNullAsync(Uri value, CancellationToken cancellationToken) { }

	private int WriteValueToBuffer(DateTime value) { }

	private int WriteValueToBuffer(DateTimeOffset value) { }

	public override void WriteWhitespace(string ws) { }

	public override Task WriteWhitespaceAsync(string ws, CancellationToken cancellationToken = null) { }

}

