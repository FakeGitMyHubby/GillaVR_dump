namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(2)]
public abstract class JsonReader : AlignOfHelper<Info>
{
	[CompilerGenerated]
	private struct <MoveToContentFromNonContentAsync>d__14 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadAndMoveToContentAsync>d__12 : AlignOfHelper<AnimatedFadeData>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadArrayIntoByteArrayAsync>d__5 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<byte[]> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private List<byte> <buffer>5__2; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReaderReadAndAssertAsync>d__2 : AlignOfHelper<Info>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private class Entry
	{
		internal readonly string Value; //Field offset: 0x10
		internal readonly int HashCode; //Field offset: 0x18
		internal Entry Next; //Field offset: 0x20

		internal Entry(string value, int hashCode, Entry next) { }

	}

	[NullableContext(0)]
	protected internal enum State : int
	{
		Start = null,
		Complete = null,
		Property = null,
		ObjectStart = null,
		Object = null,
		ArrayStart = null,
		Array = null,
		Closed = null,
		PostValue = null,
		ConstructorStart = null,
		Constructor = null,
		Error = null,
		Finished = null,
	}

	private JsonToken _tokenType; //Field offset: 0x10
	private object _value; //Field offset: 0x18
	internal char _quoteChar; //Field offset: 0x20
	internal State _currentState; //Field offset: 0x24
	private JsonPosition _currentPosition; //Field offset: 0x28
	private CultureInfo _culture; //Field offset: 0x40
	private DateTimeZoneHandling _dateTimeZoneHandling; //Field offset: 0x48
	private Nullable<int> _maxDepth; //Field offset: 0x4C
	private bool _hasExceededMaxDepth; //Field offset: 0x54
	internal DateParseHandling _dateParseHandling; //Field offset: 0x58
	internal FloatParseHandling _floatParseHandling; //Field offset: 0x5C
	private string _dateFormatString; //Field offset: 0x60
	private List<JsonPosition> _stack; //Field offset: 0x68
	[CompilerGenerated]
	private bool <CloseInput>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <SupportMultipleContent>k__BackingField; //Field offset: 0x71

	public bool CloseInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(1)]
	public CultureInfo Culture
	{
		[NullableContext(1)]
		 get { } //Length: 104
		[NullableContext(1)]
		 set { } //Length: 8
	}

	protected State CurrentState
	{
		 get { } //Length: 8
	}

	public string DateFormatString
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateParseHandling DateParseHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public DateTimeZoneHandling DateTimeZoneHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual int Depth
	{
		 get { } //Length: 124
	}

	public FloatParseHandling FloatParseHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public Nullable<int> MaxDepth
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	[Nullable(1)]
	public virtual string Path
	{
		[NullableContext(1)]
		 get { } //Length: 264
	}

	public virtual char QuoteChar
	{
		 get { } //Length: 8
		protected internal set { } //Length: 8
	}

	public bool SupportMultipleContent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public virtual JsonToken TokenType
	{
		 get { } //Length: 8
	}

	public virtual object Value
	{
		 get { } //Length: 8
	}

	public virtual Type ValueType
	{
		 get { } //Length: 16
	}

	protected JsonReader() { }

	public virtual void Close() { }

	[NullableContext(1)]
	internal JsonReaderException CreateUnexpectedEndException() { }

	protected virtual void Dispose(bool disposing) { }

	[CompilerGenerated]
	public bool get_CloseInput() { }

	[NullableContext(1)]
	public CultureInfo get_Culture() { }

	protected State get_CurrentState() { }

	public string get_DateFormatString() { }

	public DateParseHandling get_DateParseHandling() { }

	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	public virtual int get_Depth() { }

	public FloatParseHandling get_FloatParseHandling() { }

	public Nullable<int> get_MaxDepth() { }

	[NullableContext(1)]
	public virtual string get_Path() { }

	public virtual char get_QuoteChar() { }

	[CompilerGenerated]
	public bool get_SupportMultipleContent() { }

	public virtual JsonToken get_TokenType() { }

	public virtual object get_Value() { }

	public virtual Type get_ValueType() { }

	private JsonToken GetContentToken() { }

	internal JsonPosition GetPosition(int depth) { }

	private JsonContainerType GetTypeForCloseToken(JsonToken token) { }

	internal bool MoveToContent() { }

	[NullableContext(1)]
	internal Task<bool> MoveToContentAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<MoveToContentFromNonContentAsync>d__14))]
	[NullableContext(1)]
	private Task<bool> MoveToContentFromNonContentAsync(CancellationToken cancellationToken) { }

	private JsonContainerType Peek() { }

	private JsonContainerType Pop() { }

	private void Push(JsonContainerType value) { }

	public abstract bool Read() { }

	internal void ReadAndAssert() { }

	internal bool ReadAndMoveToContent() { }

	[AsyncStateMachine(typeof(<ReadAndMoveToContentAsync>d__12))]
	[NullableContext(1)]
	internal Task<bool> ReadAndMoveToContentAsync(CancellationToken cancellationToken) { }

	[NullableContext(1)]
	private bool ReadArrayElementIntoByteArrayReportDone(List<byte> buffer) { }

	[NullableContext(1)]
	internal byte[] ReadArrayIntoByteArray() { }

	[AsyncStateMachine(typeof(<ReadArrayIntoByteArrayAsync>d__5))]
	internal Task<byte[]> ReadArrayIntoByteArrayAsync(CancellationToken cancellationToken) { }

	public virtual Nullable<bool> ReadAsBoolean() { }

	[NullableContext(1)]
	public virtual Task<Nullable<bool>> ReadAsBooleanAsync(CancellationToken cancellationToken = null) { }

	public virtual byte[] ReadAsBytes() { }

	public virtual Task<byte[]> ReadAsBytesAsync(CancellationToken cancellationToken = null) { }

	public virtual Nullable<DateTime> ReadAsDateTime() { }

	[NullableContext(1)]
	public virtual Task<Nullable<DateTime>> ReadAsDateTimeAsync(CancellationToken cancellationToken = null) { }

	public virtual Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	[NullableContext(1)]
	public virtual Task<Nullable<DateTimeOffset>> ReadAsDateTimeOffsetAsync(CancellationToken cancellationToken = null) { }

	public virtual Nullable<decimal> ReadAsDecimal() { }

	[NullableContext(1)]
	public virtual Task<Nullable<decimal>> ReadAsDecimalAsync(CancellationToken cancellationToken = null) { }

	public virtual Nullable<double> ReadAsDouble() { }

	[NullableContext(1)]
	public virtual Task<Nullable<double>> ReadAsDoubleAsync(CancellationToken cancellationToken = null) { }

	public virtual Nullable<int> ReadAsInt32() { }

	[NullableContext(1)]
	public virtual Task<Nullable<int>> ReadAsInt32Async(CancellationToken cancellationToken = null) { }

	public virtual string ReadAsString() { }

	public virtual Task<string> ReadAsStringAsync(CancellationToken cancellationToken = null) { }

	[NullableContext(1)]
	public virtual Task<bool> ReadAsync(CancellationToken cancellationToken = null) { }

	internal Nullable<bool> ReadBooleanString(string s) { }

	internal Nullable<DateTimeOffset> ReadDateTimeOffsetString(string s) { }

	internal Nullable<DateTime> ReadDateTimeString(string s) { }

	internal Nullable<decimal> ReadDecimalString(string s) { }

	internal Nullable<double> ReadDoubleString(string s) { }

	internal void ReaderReadAndAssert() { }

	[AsyncStateMachine(typeof(<ReaderReadAndAssertAsync>d__2))]
	[NullableContext(1)]
	internal Task ReaderReadAndAssertAsync(CancellationToken cancellationToken) { }

	internal bool ReadForType(JsonContract contract, bool hasConverter) { }

	internal void ReadForTypeAndAssert(JsonContract contract, bool hasConverter) { }

	internal Nullable<int> ReadInt32String(string s) { }

	internal void ReadIntoWrappedTypeObject() { }

	[CompilerGenerated]
	public void set_CloseInput(bool value) { }

	[NullableContext(1)]
	public void set_Culture(CultureInfo value) { }

	public void set_DateFormatString(string value) { }

	public void set_DateParseHandling(DateParseHandling value) { }

	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	public void set_FloatParseHandling(FloatParseHandling value) { }

	public void set_MaxDepth(Nullable<int> value) { }

	protected internal virtual void set_QuoteChar(char value) { }

	[CompilerGenerated]
	public void set_SupportMultipleContent(bool value) { }

	private void SetFinished() { }

	internal void SetPostValueState(bool updateIndex) { }

	protected void SetStateBasedOnCurrent() { }

	protected void SetToken(JsonToken newToken) { }

	protected void SetToken(JsonToken newToken, object value) { }

	protected void SetToken(JsonToken newToken, object value, bool updateIndex) { }

	public void Skip() { }

	[AsyncStateMachine(typeof(<SkipAsync>d__1))]
	[NullableContext(1)]
	public Task SkipAsync(CancellationToken cancellationToken = null) { }

	private void System.IDisposable.Dispose() { }

	private void UpdateScopeWithFinishedValue() { }

	private void ValidateEnd(JsonToken endToken) { }

}

