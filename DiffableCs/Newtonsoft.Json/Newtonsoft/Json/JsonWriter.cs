namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
public abstract class JsonWriter : ArrayReader<T>
{
	[CompilerGenerated]
	private struct <<InternalWriteEndAsync>g__AwaitEnd|11_2>d : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Task task; //Field offset: 0x20
		[Nullable(0)]
		public JsonWriter <>4__this; //Field offset: 0x28
		public int LevelsToComplete; //Field offset: 0x30
		public CancellationToken CancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<InternalWriteEndAsync>g__AwaitIndent|11_1>d : ArrayHelper<XmlDictionaryString, Guid>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Task task; //Field offset: 0x20
		[Nullable(0)]
		public JsonWriter <>4__this; //Field offset: 0x28
		public JsonToken token; //Field offset: 0x30
		public CancellationToken CancellationToken; //Field offset: 0x38
		public int LevelsToComplete; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<InternalWriteEndAsync>g__AwaitProperty|11_0>d : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Task task; //Field offset: 0x20
		[Nullable(0)]
		public JsonWriter <>4__this; //Field offset: 0x28
		public CancellationToken CancellationToken; //Field offset: 0x30
		public JsonToken token; //Field offset: 0x38
		public int LevelsToComplete; //Field offset: 0x3C
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<InternalWriteEndAsync>g__AwaitRemaining|11_3>d : ArrayInitializer<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonWriter <>4__this; //Field offset: 0x20
		public CancellationToken CancellationToken; //Field offset: 0x28
		public int LevelsToComplete; //Field offset: 0x30
		private JsonToken <token>5__2; //Field offset: 0x34
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JsonSchemaModel, bool> <>9__50_0; //Field offset: 0x8
		public static Func<JsonSchemaModel, bool> <>9__50_1; //Field offset: 0x10
		public static Func<JsonSchemaModel, bool> <>9__50_2; //Field offset: 0x18
		public static Func<bool, bool> <>9__51_0; //Field offset: 0x20
		public static Func<KeyValuePair<string, bool>, bool> <>9__51_1; //Field offset: 0x28
		public static Func<KeyValuePair<string, bool>, string> <>9__51_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <ValidateEndObject>b__51_0(bool v) { }

		internal bool <ValidateEndObject>b__51_1(KeyValuePair<string, bool> kv) { }

		internal string <ValidateEndObject>b__51_2(KeyValuePair<string, bool> kv) { }

		internal bool <WriteToken>b__50_0(JsonSchemaModel s) { }

		internal bool <WriteToken>b__50_1(JsonSchemaModel s) { }

		internal bool <WriteToken>b__50_2(JsonSchemaModel s) { }

	}

	[CompilerGenerated]
	private struct <AutoCompleteAsync>d__1 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InternalWriteStartAsync>d__20 : ArrayPool<NetworkObjectPacketData>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonWriter <>4__this; //Field offset: 0x20
		public JsonToken token; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public JsonContainerType container; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteConstructorDateAsync>d__32 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonReader reader; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		public JsonWriter <>4__this; //Field offset: 0x30
		private DateTime <date>5__2; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteTokenAsync>d__30 : ArrayReader<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonWriter <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public JsonReader reader; //Field offset: 0x28
		public bool writeDateConstructorAsDate; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		public bool writeComments; //Field offset: 0x40
		public bool writeChildren; //Field offset: 0x41
		private int <initialDepth>5__2; //Field offset: 0x44
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__2; //Field offset: 0x58

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	internal enum State : int
	{
		Start = null,
		Property = null,
		ObjectStart = null,
		Object = null,
		ArrayStart = null,
		Array = null,
		ConstructorStart = null,
		Constructor = null,
		Closed = null,
		Error = null,
	}

	private static readonly State[][] StateArray; //Field offset: 0x0
	internal static readonly State[][] StateArrayTemplate; //Field offset: 0x8
	[Nullable(2)]
	private List<JsonPosition> _stack; //Field offset: 0x10
	private JsonPosition _currentPosition; //Field offset: 0x18
	private State _currentState; //Field offset: 0x30
	private Formatting _formatting; //Field offset: 0x34
	[CompilerGenerated]
	private bool <CloseOutput>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <AutoCompleteOnClose>k__BackingField; //Field offset: 0x39
	private DateFormatHandling _dateFormatHandling; //Field offset: 0x3C
	private DateTimeZoneHandling _dateTimeZoneHandling; //Field offset: 0x40
	private StringEscapeHandling _stringEscapeHandling; //Field offset: 0x44
	private FloatFormatHandling _floatFormatHandling; //Field offset: 0x48
	[Nullable(2)]
	private string _dateFormatString; //Field offset: 0x50
	[Nullable(2)]
	private CultureInfo _culture; //Field offset: 0x58

	public bool AutoCompleteOnClose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool CloseOutput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal string ContainerPath
	{
		 get { } //Length: 152
	}

	public CultureInfo Culture
	{
		 get { } //Length: 104
		 set { } //Length: 8
	}

	public DateFormatHandling DateFormatHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	[Nullable(2)]
	public string DateFormatString
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public DateTimeZoneHandling DateTimeZoneHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public FloatFormatHandling FloatFormatHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public Formatting Formatting
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public string Path
	{
		 get { } //Length: 268
	}

	public StringEscapeHandling StringEscapeHandling
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	protected internal int Top
	{
		 get { } //Length: 80
	}

	public WriteState WriteState
	{
		 get { } //Length: 164
	}

	private static JsonWriter() { }

	protected JsonWriter() { }

	[AsyncStateMachine(typeof(<<InternalWriteEndAsync>g__AwaitEnd|11_2>d))]
	[CompilerGenerated]
	private Task <InternalWriteEndAsync>g__AwaitEnd|11_2(Task task, int LevelsToComplete, CancellationToken CancellationToken) { }

	[AsyncStateMachine(typeof(<<InternalWriteEndAsync>g__AwaitIndent|11_1>d))]
	[CompilerGenerated]
	private Task <InternalWriteEndAsync>g__AwaitIndent|11_1(Task task, int LevelsToComplete, JsonToken token, CancellationToken CancellationToken) { }

	[AsyncStateMachine(typeof(<<InternalWriteEndAsync>g__AwaitProperty|11_0>d))]
	[CompilerGenerated]
	private Task <InternalWriteEndAsync>g__AwaitProperty|11_0(Task task, int LevelsToComplete, JsonToken token, CancellationToken CancellationToken) { }

	[AsyncStateMachine(typeof(<<InternalWriteEndAsync>g__AwaitRemaining|11_3>d))]
	[CompilerGenerated]
	private Task <InternalWriteEndAsync>g__AwaitRemaining|11_3(int LevelsToComplete, CancellationToken CancellationToken) { }

	internal void AutoComplete(JsonToken tokenBeingWritten) { }

	private void AutoCompleteAll() { }

	internal Task AutoCompleteAsync(JsonToken tokenBeingWritten, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<AutoCompleteAsync>d__1))]
	private Task AutoCompleteAsync(CancellationToken cancellationToken) { }

	private void AutoCompleteClose(JsonContainerType type) { }

	internal static State[][] BuildStateArray() { }

	private int CalculateLevelsToComplete(JsonContainerType type) { }

	private int CalculateWriteTokenFinalDepth(JsonReader reader) { }

	private int CalculateWriteTokenInitialDepth(JsonReader reader) { }

	public virtual void Close() { }

	public virtual Task CloseAsync(CancellationToken cancellationToken = null) { }

	private static JsonWriterException CreateUnsupportedTypeException(JsonWriter writer, object value) { }

	protected virtual void Dispose(bool disposing) { }

	public abstract void Flush() { }

	public virtual Task FlushAsync(CancellationToken cancellationToken = null) { }

	[CompilerGenerated]
	public bool get_AutoCompleteOnClose() { }

	[CompilerGenerated]
	public bool get_CloseOutput() { }

	internal string get_ContainerPath() { }

	public CultureInfo get_Culture() { }

	public DateFormatHandling get_DateFormatHandling() { }

	[NullableContext(2)]
	public string get_DateFormatString() { }

	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	public FloatFormatHandling get_FloatFormatHandling() { }

	public Formatting get_Formatting() { }

	public string get_Path() { }

	public StringEscapeHandling get_StringEscapeHandling() { }

	protected internal int get_Top() { }

	public WriteState get_WriteState() { }

	private JsonToken GetCloseTokenForType(JsonContainerType type) { }

	internal void InternalWriteComment() { }

	internal Task InternalWriteCommentAsync(CancellationToken cancellationToken) { }

	internal void InternalWriteEnd(JsonContainerType container) { }

	internal Task InternalWriteEndAsync(JsonContainerType type, CancellationToken cancellationToken) { }

	internal void InternalWritePropertyName(string name) { }

	internal Task InternalWritePropertyNameAsync(string name, CancellationToken cancellationToken) { }

	internal void InternalWriteRaw() { }

	internal void InternalWriteStart(JsonToken token, JsonContainerType container) { }

	[AsyncStateMachine(typeof(<InternalWriteStartAsync>d__20))]
	internal Task InternalWriteStartAsync(JsonToken token, JsonContainerType container, CancellationToken cancellationToken) { }

	internal void InternalWriteValue(JsonToken token) { }

	internal Task InternalWriteValueAsync(JsonToken token, CancellationToken cancellationToken) { }

	internal void InternalWriteWhitespace(string ws) { }

	private bool IsWriteTokenIncomplete(JsonReader reader, bool writeChildren, int initialDepth) { }

	internal virtual void OnStringEscapeHandlingChanged() { }

	private JsonContainerType Peek() { }

	private JsonContainerType Pop() { }

	private void Push(JsonContainerType value) { }

	private static void ResolveConvertibleValue(IConvertible convertible, out PrimitiveTypeCode typeCode, out object value) { }

	[CompilerGenerated]
	public void set_AutoCompleteOnClose(bool value) { }

	[CompilerGenerated]
	public void set_CloseOutput(bool value) { }

	public void set_Culture(CultureInfo value) { }

	public void set_DateFormatHandling(DateFormatHandling value) { }

	[NullableContext(2)]
	public void set_DateFormatString(string value) { }

	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	public void set_FloatFormatHandling(FloatFormatHandling value) { }

	public void set_Formatting(Formatting value) { }

	public void set_StringEscapeHandling(StringEscapeHandling value) { }

	protected void SetWriteState(JsonToken token, object value) { }

	protected Task SetWriteStateAsync(JsonToken token, object value, CancellationToken cancellationToken) { }

	private void System.IDisposable.Dispose() { }

	private void UpdateCurrentState() { }

	internal void UpdateScopeWithFinishedValue() { }

	[NullableContext(2)]
	public virtual void WriteComment(string text) { }

	public virtual Task WriteCommentAsync(string text, CancellationToken cancellationToken = null) { }

	private void WriteConstructorDate(JsonReader reader) { }

	[AsyncStateMachine(typeof(<WriteConstructorDateAsync>d__32))]
	private Task WriteConstructorDateAsync(JsonReader reader, CancellationToken cancellationToken) { }

	private void WriteEnd(JsonContainerType type) { }

	protected virtual void WriteEnd(JsonToken token) { }

	public virtual void WriteEnd() { }

	public virtual void WriteEndArray() { }

	public virtual Task WriteEndArrayAsync(CancellationToken cancellationToken = null) { }

	protected virtual Task WriteEndAsync(JsonToken token, CancellationToken cancellationToken) { }

	public virtual Task WriteEndAsync(CancellationToken cancellationToken = null) { }

	public virtual void WriteEndConstructor() { }

	public virtual Task WriteEndConstructorAsync(CancellationToken cancellationToken = null) { }

	internal Task WriteEndInternalAsync(CancellationToken cancellationToken) { }

	public virtual void WriteEndObject() { }

	public virtual Task WriteEndObjectAsync(CancellationToken cancellationToken = null) { }

	protected virtual void WriteIndent() { }

	protected virtual Task WriteIndentAsync(CancellationToken cancellationToken) { }

	protected virtual void WriteIndentSpace() { }

	protected virtual Task WriteIndentSpaceAsync(CancellationToken cancellationToken) { }

	public virtual void WriteNull() { }

	public virtual Task WriteNullAsync(CancellationToken cancellationToken = null) { }

	public virtual void WritePropertyName(string name) { }

	public virtual void WritePropertyName(string name, bool escape) { }

	public virtual Task WritePropertyNameAsync(string name, bool escape, CancellationToken cancellationToken = null) { }

	public virtual Task WritePropertyNameAsync(string name, CancellationToken cancellationToken = null) { }

	[NullableContext(2)]
	public virtual void WriteRaw(string json) { }

	public virtual Task WriteRawAsync(string json, CancellationToken cancellationToken = null) { }

	[NullableContext(2)]
	public virtual void WriteRawValue(string json) { }

	public virtual Task WriteRawValueAsync(string json, CancellationToken cancellationToken = null) { }

	public virtual void WriteStartArray() { }

	public virtual Task WriteStartArrayAsync(CancellationToken cancellationToken = null) { }

	public virtual void WriteStartConstructor(string name) { }

	public virtual Task WriteStartConstructorAsync(string name, CancellationToken cancellationToken = null) { }

	public virtual void WriteStartObject() { }

	public virtual Task WriteStartObjectAsync(CancellationToken cancellationToken = null) { }

	[NullableContext(2)]
	public void WriteToken(JsonToken token, object value) { }

	public void WriteToken(JsonToken token) { }

	internal virtual void WriteToken(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments) { }

	public void WriteToken(JsonReader reader) { }

	public void WriteToken(JsonReader reader, bool writeChildren) { }

	public Task WriteTokenAsync(JsonReader reader, bool writeChildren, CancellationToken cancellationToken = null) { }

	public Task WriteTokenAsync(JsonToken token, CancellationToken cancellationToken = null) { }

	public Task WriteTokenAsync(JsonToken token, object value, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<WriteTokenAsync>d__30))]
	internal virtual Task WriteTokenAsync(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments, CancellationToken cancellationToken) { }

	public Task WriteTokenAsync(JsonReader reader, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<WriteTokenSyncReadingAsync>d__31))]
	internal Task WriteTokenSyncReadingAsync(JsonReader reader, CancellationToken cancellationToken) { }

	public virtual void WriteUndefined() { }

	public virtual Task WriteUndefinedAsync(CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(Nullable<sbyte> value) { }

	[NullableContext(2)]
	public virtual void WriteValue(string value) { }

	public virtual void WriteValue(int value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(uint value) { }

	public virtual void WriteValue(long value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(ulong value) { }

	public virtual void WriteValue(float value) { }

	public virtual void WriteValue(bool value) { }

	public virtual void WriteValue(short value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(ushort value) { }

	public virtual void WriteValue(char value) { }

	public virtual void WriteValue(byte value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(sbyte value) { }

	public virtual void WriteValue(decimal value) { }

	public virtual void WriteValue(DateTime value) { }

	public virtual void WriteValue(DateTimeOffset value) { }

	public virtual void WriteValue(Guid value) { }

	public virtual void WriteValue(double value) { }

	internal static void WriteValue(JsonWriter writer, PrimitiveTypeCode typeCode, object value) { }

	public virtual void WriteValue(Nullable<int> value) { }

	public virtual void WriteValue(Nullable<byte> value) { }

	public virtual void WriteValue(Nullable<decimal> value) { }

	public virtual void WriteValue(Nullable<DateTime> value) { }

	public virtual void WriteValue(Nullable<char> value) { }

	public virtual void WriteValue(Nullable<DateTimeOffset> value) { }

	public virtual void WriteValue(Nullable<Guid> value) { }

	public virtual void WriteValue(Nullable<TimeSpan> value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(Nullable<ushort> value) { }

	[NullableContext(2)]
	public virtual void WriteValue(byte[] value) { }

	public virtual void WriteValue(TimeSpan value) { }

	[NullableContext(2)]
	public virtual void WriteValue(Uri value) { }

	[NullableContext(2)]
	public virtual void WriteValue(object value) { }

	public virtual void WriteValue(Nullable<short> value) { }

	public virtual void WriteValue(Nullable<bool> value) { }

	public virtual void WriteValue(Nullable<double> value) { }

	public virtual void WriteValue(Nullable<float> value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(Nullable<ulong> value) { }

	public virtual void WriteValue(Nullable<long> value) { }

	[CLSCompliant(False)]
	public virtual void WriteValue(Nullable<uint> value) { }

	public virtual Task WriteValueAsync(Nullable<TimeSpan> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(short value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<short> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(string value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(TimeSpan value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(long value, CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual Task WriteValueAsync(uint value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(DateTimeOffset value, CancellationToken cancellationToken = null) { }

	internal static Task WriteValueAsync(JsonWriter writer, PrimitiveTypeCode typeCode, object value, CancellationToken cancellationToken) { }

	public virtual Task WriteValueAsync(Nullable<DateTimeOffset> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(decimal value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<decimal> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<long> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(object value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(double value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(float value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<float> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Guid value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<Guid> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(int value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<int> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<double> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(DateTime value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<DateTime> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(bool value, CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual Task WriteValueAsync(Nullable<uint> value, CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual Task WriteValueAsync(sbyte value, CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual Task WriteValueAsync(ulong value, CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual Task WriteValueAsync(Nullable<ulong> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Uri value, CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual Task WriteValueAsync(ushort value, CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual Task WriteValueAsync(Nullable<ushort> value, CancellationToken cancellationToken = null) { }

	[CLSCompliant(False)]
	public virtual Task WriteValueAsync(Nullable<sbyte> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(byte value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<byte> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(byte[] value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(char value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<char> value, CancellationToken cancellationToken = null) { }

	public virtual Task WriteValueAsync(Nullable<bool> value, CancellationToken cancellationToken = null) { }

	protected virtual void WriteValueDelimiter() { }

	protected virtual Task WriteValueDelimiterAsync(CancellationToken cancellationToken) { }

	public virtual void WriteWhitespace(string ws) { }

	public virtual Task WriteWhitespaceAsync(string ws, CancellationToken cancellationToken = null) { }

}

