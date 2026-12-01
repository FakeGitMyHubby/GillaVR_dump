namespace System.Net;

internal class WebRequestStream : WebConnectionStream
{
	private struct <FinishWriting>d__31 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebRequestStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <Initialize>d__36 : IEquatable<TKey>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebRequestStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ProcessWrite>d__34 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebRequestStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public int size; //Field offset: 0x30
		public byte[] buffer; //Field offset: 0x38
		public int offset; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ReadAsync>d__28 : IEquatable<TKey>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public WebReadStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public byte[] buffer; //Field offset: 0x30
		public int offset; //Field offset: 0x38
		public int size; //Field offset: 0x3C
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <SetHeadersAsync>d__37 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebRequestStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public bool setInternalLength; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteAsyncInner>d__33 : IEquatable<TValue>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebRequestStream <>4__this; //Field offset: 0x20
		public byte[] buffer; //Field offset: 0x28
		public int offset; //Field offset: 0x30
		public int size; //Field offset: 0x34
		public CancellationToken cancellationToken; //Field offset: 0x38
		public WebCompletionSource completion; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteChunkTrailer_inner>d__39 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebRequestStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteRequestAsync>d__38 : IEquatable<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebRequestStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private BufferOffsetSize <buffer>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38
		private TaskAwaiter <>u__2; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static byte[] crlf; //Field offset: 0x0
	private MemoryStream writeBuffer; //Field offset: 0x60
	private bool requestWritten; //Field offset: 0x68
	private bool allowBuffering; //Field offset: 0x69
	private bool sendChunked; //Field offset: 0x6A
	private WebCompletionSource pendingWrite; //Field offset: 0x70
	private long totalWritten; //Field offset: 0x78
	private byte[] headers; //Field offset: 0x80
	private bool headersSent; //Field offset: 0x88
	private int completeRequestWritten; //Field offset: 0x8C
	private int chunkTrailerWritten; //Field offset: 0x90
	internal readonly string ME; //Field offset: 0x98
	private readonly Stream <InnerStream>k__BackingField; //Field offset: 0xA0
	private readonly bool <KeepAlive>k__BackingField; //Field offset: 0xA8

	public override bool CanRead
	{
		 get { } //Length: 8
	}

	public override bool CanWrite
	{
		 get { } //Length: 8
	}

	internal bool HasWriteBuffer
	{
		 get { } //Length: 48
	}

	internal Stream InnerStream
	{
		 get { } //Length: 8
	}

	public bool KeepAlive
	{
		 get { } //Length: 8
	}

	internal bool SendChunked
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int WriteBufferLength
	{
		 get { } //Length: 68
	}

	private static WebRequestStream() { }

	public WebRequestStream(WebConnection connection, WebOperation operation, Stream stream, WebConnectionTunnel tunnel) { }

	private void CheckWriteOverflow(long contentLength, long totalWritten, long size) { }

	protected override void Close_internal(ref bool disposed) { }

	private Task FinishWriting(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanWrite() { }

	internal bool get_HasWriteBuffer() { }

	internal Stream get_InnerStream() { }

	public bool get_KeepAlive() { }

	internal bool get_SendChunked() { }

	internal int get_WriteBufferLength() { }

	internal BufferOffsetSize GetWriteBuffer() { }

	internal Task Initialize(CancellationToken cancellationToken) { }

	internal void KillBuffer() { }

	private Task ProcessWrite(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	internal void set_SendChunked(bool value) { }

	private Task SetHeadersAsync(bool setInternalLength, CancellationToken cancellationToken) { }

	protected override bool TryReadFromBufferedContent(byte[] buffer, int offset, int count, out int result) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	private Task WriteAsyncInner(byte[] buffer, int offset, int size, WebCompletionSource completion, CancellationToken cancellationToken) { }

	private Task WriteChunkTrailer() { }

	private Task WriteChunkTrailer_inner(CancellationToken cancellationToken) { }

	internal Task WriteRequestAsync(CancellationToken cancellationToken) { }

}

