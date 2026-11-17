namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
public class JsonTextReader : JsonReader, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass93_0
	{
		[Nullable(0)]
		public IReferenceResolver value; //Field offset: 0x10

		public <>c__DisplayClass93_0() { }

		internal IReferenceResolver <set_ReferenceResolver>b__0() { }

	}

	[CompilerGenerated]
	private struct <DoReadAsBooleanAsync>d__40 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Nullable<bool>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private BigInteger <i>5__2; //Field offset: 0x40
		private bool <isTrue>5__3; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x58

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoReadAsBytesAsync>d__42 : AlignOfHelper<Request>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<byte[]> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private bool <isWrapped>5__2; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private byte[] <data>5__3; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<byte[]> <>u__3; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoReadAsDateTimeAsync>d__45 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Nullable<DateTime>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoReadAsDateTimeOffsetAsync>d__47 : AlignOfHelper<BackgroundRepeatInstance>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Nullable<DateTimeOffset>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoReadAsDecimalAsync>d__49 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Nullable<decimal>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoReadAsDoubleAsync>d__51 : AlignOfHelper<TessellationJobParameters>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Nullable<double>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoReadAsInt32Async>d__53 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Nullable<int>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoReadAsStringAsync>d__55 : AlignOfHelper<GPUComponentUploadSource>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<string> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoReadAsync>d__3 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Task<bool> task; //Field offset: 0x20
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EatWhitespaceAsync>d__17 : AlignOfHelper<FreeBitsChunk>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleNullAsync>d__35 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <MatchAndSetAsync>d__21 : AlignOfHelper<OccluderContextSlot>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string value; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public JsonToken newToken; //Field offset: 0x38
		[Nullable(0)]
		public object tokenValue; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <MatchValueAsync>d__19 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string value; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <MatchValueWithTrailingSeparatorAsync>d__20 : AlignOfHelper<Painter2DJobData>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string value; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseCommentAsync>d__16 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public bool setToken; //Field offset: 0x30
		private bool <singlelineComment>5__2; //Field offset: 0x31
		private int <initialPosition>5__3; //Field offset: 0x34
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__3; //Field offset: 0x58

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseConstructorAsync>d__25 : AlignOfHelper<Brick>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private int <initialPosition>5__2; //Field offset: 0x40
		private int <endPosition>5__3; //Field offset: 0x44
		[Nullable(0)]
		private string <constructorName>5__4; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__3; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseNumberAsync>d__29 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public ReadType readType; //Field offset: 0x30
		private char <firstChar>5__2; //Field offset: 0x34
		private int <initialPosition>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseNumberNaNAsync>d__26 : AlignOfHelper<SplitInfo>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		public ReadType readType; //Field offset: 0x20
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ReadType <>7__wrap1; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseNumberNegativeInfinityAsync>d__28 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		public ReadType readType; //Field offset: 0x20
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ReadType <>7__wrap1; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseNumberPositiveInfinityAsync>d__27 : AlignOfHelper<UnsafePerCameraInstanceData>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		public ReadType readType; //Field offset: 0x20
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ReadType <>7__wrap1; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseObjectAsync>d__15 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__3; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParsePostValueAsync>d__4 : AlignOfHelper<MemoryBlock>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public bool ignoreComments; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParsePropertyAsync>d__31 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private char <quoteChar>5__2; //Field offset: 0x30
		[Nullable(0)]
		private string <propertyName>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseStringAsync>d__18 : AlignOfHelper<LightData>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x28
		public char quote; //Field offset: 0x30
		public ReadType readType; //Field offset: 0x34
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseUnicodeAsync>d__12 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<char> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseUnquotedPropertyAsync>d__33 : AlignOfHelper<Slot>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private int <initialPosition>5__2; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseValueAsync>d__8 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__3; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<object> <>u__4; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessCarriageReturnAsync>d__11 : AlignOfHelper<CircleGeometryElement>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Task<bool> task; //Field offset: 0x20
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadCharsAsync>d__14 : T
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public int relativePosition; //Field offset: 0x28
		public bool append; //Field offset: 0x2C
		public CancellationToken cancellationToken; //Field offset: 0x30
		private int <charsRequired>5__2; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadDataAsync>d__7 : AlignOfHelper<LineElement>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public bool append; //Field offset: 0x28
		public int charsRequired; //Field offset: 0x2C
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadFinishedAsync>d__36 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadFromFinishedAsync>d__5 : Array256<T>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadIntoWrappedTypeObjectAsync>d__43 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadNullCharAsync>d__34 : Array32768<TableEntry>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadNumberIntoBufferAsync>d__32 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private int <charPos>5__2; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadNumberValueAsync>d__38 : Array4096<T>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<object> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public ReadType readType; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<object> <>u__3; //Field offset: 0x58

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadStringIntoBufferAsync>d__9 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonTextReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public char quote; //Field offset: 0x30
		private int <charPos>5__2; //Field offset: 0x34
		private int <initialPosition>5__3; //Field offset: 0x38
		private int <lastWritePosition>5__4; //Field offset: 0x3C
		private int <escapeStartPos>5__5; //Field offset: 0x40
		private char <writeChar>5__6; //Field offset: 0x44
		[Nullable(0)]
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__2; //Field offset: 0x58
		[Nullable(0)]
		private ConfiguredTaskAwaiter<char> <>u__3; //Field offset: 0x68
		private bool <anotherHighSurrogate>5__7; //Field offset: 0x78
		private char <highSurrogate>5__8; //Field offset: 0x7A
		private ConfiguredTaskAwaiter <>u__4; //Field offset: 0x80

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const char UnicodeReplacementChar = null; //Field offset: 0x0
	private const int MaximumJavascriptIntegerCharacterLength = null; //Field offset: 0x0
	private const int LargeBufferLength = null; //Field offset: 0x0
	private readonly bool _safeAsync; //Field offset: 0x72
	private readonly TextReader _reader; //Field offset: 0x78
	[Nullable(2)]
	private char[] _chars; //Field offset: 0x80
	private int _charsUsed; //Field offset: 0x88
	private int _charPos; //Field offset: 0x8C
	private int _lineStartPos; //Field offset: 0x90
	private int _lineNumber; //Field offset: 0x94
	private bool _isEndOfFile; //Field offset: 0x98
	private StringBuffer _stringBuffer; //Field offset: 0xA0
	private StringReference _stringReference; //Field offset: 0xB0
	[Nullable(2)]
	private IArrayPool<char> _arrayPool; //Field offset: 0xC0
	[CompilerGenerated]
	[Nullable(2)]
	private JsonNameTable <PropertyNameTable>k__BackingField; //Field offset: 0xC8

	[Nullable(2)]
	public IArrayPool<char> ArrayPool
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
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

	[Nullable(2)]
	public JsonNameTable PropertyNameTable
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public JsonTextReader(TextReader reader) { }

	private static object BigIntegerParse(string number, CultureInfo culture) { }

	private static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count) { }

	private void ClearRecentString() { }

	public override void Close() { }

	private char ConvertUnicode(bool enoughChars) { }

	private JsonReaderException CreateUnexpectedCharacterException(char c) { }

	[AsyncStateMachine(typeof(<DoReadAsBooleanAsync>d__40))]
	internal Task<Nullable<bool>> DoReadAsBooleanAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoReadAsBytesAsync>d__42))]
	internal Task<byte[]> DoReadAsBytesAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoReadAsDateTimeAsync>d__45))]
	internal Task<Nullable<DateTime>> DoReadAsDateTimeAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoReadAsDateTimeOffsetAsync>d__47))]
	internal Task<Nullable<DateTimeOffset>> DoReadAsDateTimeOffsetAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoReadAsDecimalAsync>d__49))]
	internal Task<Nullable<decimal>> DoReadAsDecimalAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoReadAsDoubleAsync>d__51))]
	internal Task<Nullable<double>> DoReadAsDoubleAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoReadAsInt32Async>d__53))]
	internal Task<Nullable<int>> DoReadAsInt32Async(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoReadAsStringAsync>d__55))]
	internal Task<string> DoReadAsStringAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoReadAsync>d__3))]
	private Task<bool> DoReadAsync(Task<bool> task, CancellationToken cancellationToken) { }

	internal Task<bool> DoReadAsync(CancellationToken cancellationToken) { }

	private void EatWhitespace() { }

	[AsyncStateMachine(typeof(<EatWhitespaceAsync>d__17))]
	private Task EatWhitespaceAsync(CancellationToken cancellationToken) { }

	private void EndComment(bool setToken, int initialPosition, int endPosition) { }

	private void EnsureBuffer() { }

	private void EnsureBufferNotEmpty() { }

	private bool EnsureChars(int relativePosition, bool append) { }

	private Task<bool> EnsureCharsAsync(int relativePosition, bool append, CancellationToken cancellationToken) { }

	[NullableContext(2)]
	private object FinishReadQuotedNumber(ReadType readType) { }

	[NullableContext(2)]
	private object FinishReadQuotedStringValue(ReadType readType) { }

	private void FinishReadStringIntoBuffer(int charPos, int initialPosition, int lastWritePosition) { }

	[NullableContext(2)]
	public IArrayPool<char> get_ArrayPool() { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public JsonNameTable get_PropertyNameTable() { }

	private void HandleNull() { }

	[AsyncStateMachine(typeof(<HandleNullAsync>d__35))]
	private Task HandleNullAsync(CancellationToken cancellationToken) { }

	public bool HasLineInfo() { }

	private bool IsSeparator(char c) { }

	[AsyncStateMachine(typeof(<MatchAndSetAsync>d__21))]
	private Task MatchAndSetAsync(string value, JsonToken newToken, object tokenValue, CancellationToken cancellationToken) { }

	private bool MatchValue(bool enoughChars, string value) { }

	private bool MatchValue(string value) { }

	[AsyncStateMachine(typeof(<MatchValueAsync>d__19))]
	private Task<bool> MatchValueAsync(string value, CancellationToken cancellationToken) { }

	private bool MatchValueWithTrailingSeparator(string value) { }

	[AsyncStateMachine(typeof(<MatchValueWithTrailingSeparatorAsync>d__20))]
	private Task<bool> MatchValueWithTrailingSeparatorAsync(string value, CancellationToken cancellationToken) { }

	private void OnNewLine(int pos) { }

	private void ParseComment(bool setToken) { }

	[AsyncStateMachine(typeof(<ParseCommentAsync>d__16))]
	private Task ParseCommentAsync(bool setToken, CancellationToken cancellationToken) { }

	private void ParseConstructor() { }

	[AsyncStateMachine(typeof(<ParseConstructorAsync>d__25))]
	private Task ParseConstructorAsync(CancellationToken cancellationToken) { }

	private void ParseFalse() { }

	private Task ParseFalseAsync(CancellationToken cancellationToken) { }

	private void ParseNull() { }

	private Task ParseNullAsync(CancellationToken cancellationToken) { }

	private void ParseNumber(ReadType readType) { }

	[AsyncStateMachine(typeof(<ParseNumberAsync>d__29))]
	private Task ParseNumberAsync(ReadType readType, CancellationToken cancellationToken) { }

	private object ParseNumberNaN(ReadType readType) { }

	private object ParseNumberNaN(ReadType readType, bool matched) { }

	[AsyncStateMachine(typeof(<ParseNumberNaNAsync>d__26))]
	private Task<object> ParseNumberNaNAsync(ReadType readType, CancellationToken cancellationToken) { }

	private object ParseNumberNegativeInfinity(ReadType readType, bool matched) { }

	private object ParseNumberNegativeInfinity(ReadType readType) { }

	[AsyncStateMachine(typeof(<ParseNumberNegativeInfinityAsync>d__28))]
	private Task<object> ParseNumberNegativeInfinityAsync(ReadType readType, CancellationToken cancellationToken) { }

	private object ParseNumberPositiveInfinity(ReadType readType) { }

	private object ParseNumberPositiveInfinity(ReadType readType, bool matched) { }

	[AsyncStateMachine(typeof(<ParseNumberPositiveInfinityAsync>d__27))]
	private Task<object> ParseNumberPositiveInfinityAsync(ReadType readType, CancellationToken cancellationToken) { }

	private bool ParseObject() { }

	[AsyncStateMachine(typeof(<ParseObjectAsync>d__15))]
	private Task<bool> ParseObjectAsync(CancellationToken cancellationToken) { }

	private bool ParsePostValue(bool ignoreComments) { }

	[AsyncStateMachine(typeof(<ParsePostValueAsync>d__4))]
	private Task<bool> ParsePostValueAsync(bool ignoreComments, CancellationToken cancellationToken) { }

	private bool ParseProperty() { }

	[AsyncStateMachine(typeof(<ParsePropertyAsync>d__31))]
	private Task<bool> ParsePropertyAsync(CancellationToken cancellationToken) { }

	private void ParseReadNumber(ReadType readType, char firstChar, int initialPosition) { }

	private void ParseReadString(char quote, ReadType readType) { }

	private void ParseString(char quote, ReadType readType) { }

	[AsyncStateMachine(typeof(<ParseStringAsync>d__18))]
	private Task ParseStringAsync(char quote, ReadType readType, CancellationToken cancellationToken) { }

	private void ParseTrue() { }

	private Task ParseTrueAsync(CancellationToken cancellationToken) { }

	private void ParseUndefined() { }

	private Task ParseUndefinedAsync(CancellationToken cancellationToken) { }

	private char ParseUnicode() { }

	[AsyncStateMachine(typeof(<ParseUnicodeAsync>d__12))]
	private Task<char> ParseUnicodeAsync(CancellationToken cancellationToken) { }

	private void ParseUnquotedProperty() { }

	[AsyncStateMachine(typeof(<ParseUnquotedPropertyAsync>d__33))]
	private Task ParseUnquotedPropertyAsync(CancellationToken cancellationToken) { }

	private bool ParseValue() { }

	[AsyncStateMachine(typeof(<ParseValueAsync>d__8))]
	private Task<bool> ParseValueAsync(CancellationToken cancellationToken) { }

	private void PrepareBufferForReadData(bool append, int charsRequired) { }

	private void ProcessCarriageReturn(bool append) { }

	[AsyncStateMachine(typeof(<ProcessCarriageReturnAsync>d__11))]
	private Task ProcessCarriageReturnAsync(Task<bool> task) { }

	private Task ProcessCarriageReturnAsync(bool append, CancellationToken cancellationToken) { }

	private void ProcessLineFeed() { }

	private void ProcessValueComma() { }

	public override bool Read() { }

	public override Nullable<bool> ReadAsBoolean() { }

	public override Task<Nullable<bool>> ReadAsBooleanAsync(CancellationToken cancellationToken = null) { }

	[NullableContext(2)]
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

	[NullableContext(2)]
	public override string ReadAsString() { }

	public override Task<string> ReadAsStringAsync(CancellationToken cancellationToken = null) { }

	public override Task<bool> ReadAsync(CancellationToken cancellationToken = null) { }

	private bool ReadChars(int relativePosition, bool append) { }

	[AsyncStateMachine(typeof(<ReadCharsAsync>d__14))]
	private Task<bool> ReadCharsAsync(int relativePosition, bool append, CancellationToken cancellationToken) { }

	private int ReadData(bool append) { }

	private int ReadData(bool append, int charsRequired) { }

	private Task<int> ReadDataAsync(bool append, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadDataAsync>d__7))]
	private Task<int> ReadDataAsync(bool append, int charsRequired, CancellationToken cancellationToken) { }

	private void ReadFinished() { }

	[AsyncStateMachine(typeof(<ReadFinishedAsync>d__36))]
	private Task ReadFinishedAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadFromFinishedAsync>d__5))]
	private Task<bool> ReadFromFinishedAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadIntoWrappedTypeObjectAsync>d__43))]
	private Task ReadIntoWrappedTypeObjectAsync(CancellationToken cancellationToken) { }

	private bool ReadNullChar() { }

	[AsyncStateMachine(typeof(<ReadNullCharAsync>d__34))]
	private Task<bool> ReadNullCharAsync(CancellationToken cancellationToken) { }

	private bool ReadNumberCharIntoBuffer(char currentChar, int charPos) { }

	private void ReadNumberIntoBuffer() { }

	[AsyncStateMachine(typeof(<ReadNumberIntoBufferAsync>d__32))]
	private Task ReadNumberIntoBufferAsync(CancellationToken cancellationToken) { }

	[NullableContext(2)]
	private object ReadNumberValue(ReadType readType) { }

	[AsyncStateMachine(typeof(<ReadNumberValueAsync>d__38))]
	private Task<object> ReadNumberValueAsync(ReadType readType, CancellationToken cancellationToken) { }

	private void ReadStringIntoBuffer(char quote) { }

	[AsyncStateMachine(typeof(<ReadStringIntoBufferAsync>d__9))]
	private Task ReadStringIntoBufferAsync(char quote, CancellationToken cancellationToken) { }

	[NullableContext(2)]
	private object ReadStringValue(ReadType readType) { }

	[AsyncStateMachine(typeof(<ReadStringValueAsync>d__37))]
	private Task<object> ReadStringValueAsync(ReadType readType, CancellationToken cancellationToken) { }

	private bool ReadUnquotedPropertyReportIfDone(char currentChar, int initialPosition) { }

	[NullableContext(2)]
	public void set_ArrayPool(IArrayPool<char> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_PropertyNameTable(JsonNameTable value) { }

	private void SetNewLine(bool hasNextChar) { }

	private void ShiftBufferIfNeeded() { }

	private JsonReaderException ThrowReaderError(string message, Exception ex = null) { }

	private bool ValidIdentifierChar(char value) { }

	private void WriteCharToBuffer(char writeChar, int lastWritePosition, int writeToPosition) { }

}

