namespace System.Security.Cryptography;

public class CryptoStream : Stream, TKey
{
	[CompilerGenerated]
	private struct <ReadAsyncCore>d__42 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public int count; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public CryptoStream <>4__this; //Field offset: 0x28
		public byte[] buffer; //Field offset: 0x30
		public bool useAsync; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		private int <bytesToDeliver>5__2; //Field offset: 0x48
		private int <currentOutputIndex>5__3; //Field offset: 0x4C
		private int <numWholeBlocksInBytes>5__4; //Field offset: 0x50
		private byte[] <tempInputBuffer>5__5; //Field offset: 0x58
		private byte[] <tempOutputBuffer>5__6; //Field offset: 0x60
		private ValueTaskAwaiter<int> <>u__1; //Field offset: 0x68

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadAsyncInternal>d__37 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public CryptoStream <>4__this; //Field offset: 0x20
		public byte[] buffer; //Field offset: 0x28
		public int offset; //Field offset: 0x30
		public int count; //Field offset: 0x34
		public CancellationToken cancellationToken; //Field offset: 0x38
		private SemaphoreSlim <semaphore>5__2; //Field offset: 0x40
		private ForceAsyncAwaiter <>u__1; //Field offset: 0x48
		private TaskAwaiter<int> <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAsyncCore>d__49 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int count; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public CryptoStream <>4__this; //Field offset: 0x28
		public byte[] buffer; //Field offset: 0x30
		public bool useAsync; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		private int <bytesToWrite>5__2; //Field offset: 0x48
		private int <currentInputIndex>5__3; //Field offset: 0x4C
		private int <numOutputBytes>5__4; //Field offset: 0x50
		private ValueTaskAwaiter <>u__1; //Field offset: 0x58
		private int <numWholeBlocksInBytes>5__5; //Field offset: 0x68
		private byte[] <tempOutputBuffer>5__6; //Field offset: 0x70

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAsyncInternal>d__46 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CryptoStream <>4__this; //Field offset: 0x20
		public byte[] buffer; //Field offset: 0x28
		public int offset; //Field offset: 0x30
		public int count; //Field offset: 0x34
		public CancellationToken cancellationToken; //Field offset: 0x38
		private SemaphoreSlim <semaphore>5__2; //Field offset: 0x40
		private ForceAsyncAwaiter <>u__1; //Field offset: 0x48
		private TaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class EvidenceEnumerator : T
	{
		private IEnumerator currentEnum; //Field offset: 0x10
		private IEnumerator hostEnum; //Field offset: 0x18
		private IEnumerator assemblyEnum; //Field offset: 0x20

		public object Current
		{
			 get { } //Length: 164
		}

		public EvidenceEnumerator(IEnumerator hostenum, IEnumerator assemblyenum) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private readonly Stream _stream; //Field offset: 0x28
	private readonly ICryptoTransform _transform; //Field offset: 0x30
	private readonly CryptoStreamMode _transformMode; //Field offset: 0x38
	private byte[] _inputBuffer; //Field offset: 0x40
	private int _inputBufferIndex; //Field offset: 0x48
	private int _inputBlockSize; //Field offset: 0x4C
	private byte[] _outputBuffer; //Field offset: 0x50
	private int _outputBufferIndex; //Field offset: 0x58
	private int _outputBlockSize; //Field offset: 0x5C
	private bool _canRead; //Field offset: 0x60
	private bool _canWrite; //Field offset: 0x61
	private bool _finalBlockTransformed; //Field offset: 0x62
	private SemaphoreSlim _lazyAsyncActiveSemaphore; //Field offset: 0x68
	private readonly bool _leaveOpen; //Field offset: 0x70

	private SemaphoreSlim AsyncActiveSemaphore
	{
		 get { } //Length: 480
	}

	public override bool CanRead
	{
		 get { } //Length: 8
	}

	public override bool CanSeek
	{
		 get { } //Length: 8
	}

	public override bool CanWrite
	{
		 get { } //Length: 8
	}

	public bool HasFlushedFinalBlock
	{
		 get { } //Length: 8
	}

	public override long Length
	{
		 get { } //Length: 76
	}

	public override long Position
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public CryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode) { }

	public CryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode, bool leaveOpen) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	private void CheckReadArguments(byte[] buffer, int offset, int count) { }

	private void CheckWriteArguments(byte[] buffer, int offset, int count) { }

	public void Clear() { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public void FlushFinalBlock() { }

	private SemaphoreSlim get_AsyncActiveSemaphore() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public bool get_HasFlushedFinalBlock() { }

	public override long get_Length() { }

	public override long get_Position() { }

	private void InitializeBuffer() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadAsyncCore>d__42))]
	private Task<int> ReadAsyncCore(byte[] buffer, int offset, int count, CancellationToken cancellationToken, bool useAsync) { }

	[AsyncStateMachine(typeof(<ReadAsyncInternal>d__37))]
	private Task<int> ReadAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<WriteAsyncCore>d__49))]
	private Task WriteAsyncCore(byte[] buffer, int offset, int count, CancellationToken cancellationToken, bool useAsync) { }

	[AsyncStateMachine(typeof(<WriteAsyncInternal>d__46))]
	private Task WriteAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override void WriteByte(byte value) { }

}

