namespace System.IO;

public class StreamWriter : TextWriter
{
	[CompilerGenerated]
	private struct <ReadBufferAsync>d__69 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public StreamReader <>4__this; //Field offset: 0x20
		private byte[] <tmpByteBuffer>5__2; //Field offset: 0x28
		private Stream <tmpStream>5__3; //Field offset: 0x30
		private ConfiguredValueTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAsyncInternal>d__57 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int charPos; //Field offset: 0x20
		public int charLen; //Field offset: 0x24
		public StreamWriter _this; //Field offset: 0x28
		public char[] charBuffer; //Field offset: 0x30
		public char value; //Field offset: 0x38
		public bool appendNewLine; //Field offset: 0x3A
		public char[] coreNewLine; //Field offset: 0x40
		public bool autoFlush; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50
		private int <i>5__2; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAsyncInternal>d__59 : TKey
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string value; //Field offset: 0x20
		public int charPos; //Field offset: 0x28
		public int charLen; //Field offset: 0x2C
		public StreamWriter _this; //Field offset: 0x30
		public char[] charBuffer; //Field offset: 0x38
		public bool appendNewLine; //Field offset: 0x40
		public char[] coreNewLine; //Field offset: 0x48
		public bool autoFlush; //Field offset: 0x50
		private int <count>5__2; //Field offset: 0x54
		private int <index>5__3; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x60
		private int <i>5__4; //Field offset: 0x70

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAsyncInternal>d__62 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int charPos; //Field offset: 0x20
		public int charLen; //Field offset: 0x24
		public StreamWriter _this; //Field offset: 0x28
		public char[] charBuffer; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		public ReadOnlyMemory<char> source; //Field offset: 0x40
		public bool appendNewLine; //Field offset: 0x50
		public char[] coreNewLine; //Field offset: 0x58
		public bool autoFlush; //Field offset: 0x60
		private int <copied>5__2; //Field offset: 0x64
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x68
		private int <i>5__3; //Field offset: 0x78

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static readonly StreamWriter Null; //Field offset: 0x0
	private Stream _stream; //Field offset: 0x30
	private Encoding _encoding; //Field offset: 0x38
	private Encoder _encoder; //Field offset: 0x40
	private byte[] _byteBuffer; //Field offset: 0x48
	private char[] _charBuffer; //Field offset: 0x50
	private int _charPos; //Field offset: 0x58
	private int _charLen; //Field offset: 0x5C
	private bool _autoFlush; //Field offset: 0x60
	private bool _haveWrittenPreamble; //Field offset: 0x61
	private bool _closable; //Field offset: 0x62
	private Task _asyncWriteTask; //Field offset: 0x68

	public virtual bool AutoFlush
	{
		 set { } //Length: 64
	}

	public virtual Stream BaseStream
	{
		 get { } //Length: 8
	}

	private int CharPos_Prop
	{
		 set { } //Length: 8
	}

	public override Encoding Encoding
	{
		 get { } //Length: 8
	}

	private bool HaveWrittenPreamble_Prop
	{
		 set { } //Length: 8
	}

	internal bool LeaveOpen
	{
		 get { } //Length: 16
	}

	private static Encoding UTF8NoBOM
	{
		 get { } //Length: 80
	}

	private static StreamWriter() { }

	public StreamWriter(string path, bool append, Encoding encoding, int bufferSize) { }

	public StreamWriter(string path, bool append) { }

	internal StreamWriter() { }

	public StreamWriter(Stream stream) { }

	public StreamWriter(Stream stream, Encoding encoding) { }

	public StreamWriter(Stream stream, Encoding encoding, int bufferSize) { }

	public StreamWriter(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen) { }

	public StreamWriter(string path) { }

	private void CheckAsyncTaskInProgress() { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	public override void Flush() { }

	private void Flush(bool flushStream, bool flushEncoder) { }

	public override Task FlushAsync() { }

	[AsyncStateMachine(typeof(<FlushAsyncInternal>d__74))]
	private static Task FlushAsyncInternal(StreamWriter _this, bool flushStream, bool flushEncoder, char[] charBuffer, int charPos, bool haveWrittenPreamble, Encoding encoding, Encoder encoder, byte[] byteBuffer, Stream stream, CancellationToken cancellationToken) { }

	private Task FlushAsyncInternal(bool flushStream, bool flushEncoder, char[] sCharBuffer, int sCharPos, CancellationToken cancellationToken = null) { }

	public virtual Stream get_BaseStream() { }

	public override Encoding get_Encoding() { }

	internal bool get_LeaveOpen() { }

	private static Encoding get_UTF8NoBOM() { }

	private void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen) { }

	public virtual void set_AutoFlush(bool value) { }

	private void set_CharPos_Prop(int value) { }

	private void set_HaveWrittenPreamble_Prop(bool value) { }

	private static void ThrowAsyncIOInProgress() { }

	public override void Write(ReadOnlySpan<char> buffer) { }

	public override void Write(char[] buffer, int index, int count) { }

	public override void Write(char[] buffer) { }

	public override void Write(char value) { }

	public override void Write(string value) { }

	public override Task WriteAsync(char value) { }

	public override Task WriteAsync(string value) { }

	public override Task WriteAsync(char[] buffer, int index, int count) { }

	[AsyncStateMachine(typeof(<WriteAsyncInternal>d__57))]
	private static Task WriteAsyncInternal(StreamWriter _this, char value, char[] charBuffer, int charPos, int charLen, char[] coreNewLine, bool autoFlush, bool appendNewLine) { }

	[AsyncStateMachine(typeof(<WriteAsyncInternal>d__59))]
	private static Task WriteAsyncInternal(StreamWriter _this, string value, char[] charBuffer, int charPos, int charLen, char[] coreNewLine, bool autoFlush, bool appendNewLine) { }

	[AsyncStateMachine(typeof(<WriteAsyncInternal>d__62))]
	private static Task WriteAsyncInternal(StreamWriter _this, ReadOnlyMemory<char> source, char[] charBuffer, int charPos, int charLen, char[] coreNewLine, bool autoFlush, bool appendNewLine, CancellationToken cancellationToken) { }

	public override void WriteLine(string value) { }

	private void WriteSpan(ReadOnlySpan<char> buffer, bool appendNewLine) { }

}

