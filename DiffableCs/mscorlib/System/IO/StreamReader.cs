namespace System.IO;

public class StreamReader : TextReader
{
	[CompilerGenerated]
	private struct <ReadAsyncInternal>d__66 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public StreamReader <>4__this; //Field offset: 0x28
		public Memory<char> buffer; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x40
		private int <charsRead>5__2; //Field offset: 0x48
		private bool <readToUserBuffer>5__3; //Field offset: 0x4C
		private byte[] <tmpByteBuffer>5__4; //Field offset: 0x50
		private Stream <tmpStream>5__5; //Field offset: 0x58
		private int <count>5__6; //Field offset: 0x60
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x68
		private int <n>5__7; //Field offset: 0x78
		private ConfiguredValueTaskAwaiter<int> <>u__2; //Field offset: 0x80

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class LockedStack
	{
		private readonly T[][] _arrays; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private uint _firstStackItemMS; //Field offset: 0x0

		public LockedStack() { }

		public void Trim(uint tickCount, int id, MemoryPressure<T> pressure, int bucketSize) { }

		public T[] TryPop() { }

		public bool TryPush(T[] array) { }

	}

	private class NullStreamReader : StreamReader
	{

		public override Stream BaseStream
		{
			 get { } //Length: 88
		}

		public override Encoding CurrentEncoding
		{
			 get { } //Length: 8
		}

		internal NullStreamReader() { }

		protected override void Dispose(bool disposing) { }

		public override Stream get_BaseStream() { }

		public override Encoding get_CurrentEncoding() { }

		public override int Peek() { }

		public override int Read() { }

		public override int Read(char[] buffer, int index, int count) { }

		internal override int ReadBuffer() { }

		public override string ReadLine() { }

		public override string ReadToEnd() { }

	}

	public static readonly StreamReader Null; //Field offset: 0x0
	private Stream _stream; //Field offset: 0x18
	private Encoding _encoding; //Field offset: 0x20
	private Decoder _decoder; //Field offset: 0x28
	private byte[] _byteBuffer; //Field offset: 0x30
	private char[] _charBuffer; //Field offset: 0x38
	private int _charPos; //Field offset: 0x40
	private int _charLen; //Field offset: 0x44
	private int _byteLen; //Field offset: 0x48
	private int _bytePos; //Field offset: 0x4C
	private int _maxCharsPerBuffer; //Field offset: 0x50
	private bool _detectEncoding; //Field offset: 0x54
	private bool _checkPreamble; //Field offset: 0x55
	private bool _isBlocked; //Field offset: 0x56
	private bool _closable; //Field offset: 0x57
	private Task _asyncReadTask; //Field offset: 0x58

	public virtual Stream BaseStream
	{
		 get { } //Length: 8
	}

	public virtual Encoding CurrentEncoding
	{
		 get { } //Length: 8
	}

	internal bool LeaveOpen
	{
		 get { } //Length: 16
	}

	private static StreamReader() { }

	public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize) { }

	internal StreamReader() { }

	public StreamReader(Stream stream) { }

	public StreamReader(Stream stream, bool detectEncodingFromByteOrderMarks) { }

	public StreamReader(Stream stream, Encoding encoding) { }

	public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen) { }

	public StreamReader(string path) { }

	public StreamReader(string path, bool detectEncodingFromByteOrderMarks) { }

	public StreamReader(string path, Encoding encoding) { }

	public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks) { }

	private void CheckAsyncTaskInProgress() { }

	public override void Close() { }

	private void CompressBuffer(int n) { }

	internal bool DataAvailable() { }

	private void DetectEncoding() { }

	protected override void Dispose(bool disposing) { }

	public virtual Stream get_BaseStream() { }

	public virtual Encoding get_CurrentEncoding() { }

	internal bool get_LeaveOpen() { }

	private void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen) { }

	internal void Init(Stream stream) { }

	private bool IsPreamble() { }

	public override int Peek() { }

	public override int Read(char[] buffer, int index, int count) { }

	public override int Read(Span<char> buffer) { }

	public override int Read() { }

	public override Task<int> ReadAsync(char[] buffer, int index, int count) { }

	[AsyncStateMachine(typeof(<ReadAsyncInternal>d__66))]
	internal override ValueTask<int> ReadAsyncInternal(Memory<char> buffer, CancellationToken cancellationToken) { }

	internal virtual int ReadBuffer() { }

	private int ReadBuffer(Span<char> userBuffer, out bool readToUserBuffer) { }

	[AsyncStateMachine(typeof(<ReadBufferAsync>d__69))]
	private Task<int> ReadBufferAsync() { }

	public override string ReadLine() { }

	private int ReadSpan(Span<char> buffer) { }

	public override string ReadToEnd() { }

	private static void ThrowAsyncIOInProgress() { }

}

