namespace System.Net;

internal class WebResponseStream : WebConnectionStream
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public WebResponseStream <>4__this; //Field offset: 0x10
		public byte[] buffer; //Field offset: 0x18
		public int offset; //Field offset: 0x20
		public int size; //Field offset: 0x24

		public <>c__DisplayClass41_0() { }

		internal Task<int> <ProcessRead>b__0(CancellationToken ct) { }

		internal void <ProcessRead>b__1() { }

		internal bool <ProcessRead>b__2() { }

	}

	[CompilerGenerated]
	private struct <ReadAllAsync>d__48 : T5
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebResponseStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public bool resending; //Field offset: 0x30
		private WebCompletionSource <completion>5__2; //Field offset: 0x38
		private CancellationTokenSource <timeoutCts>5__3; //Field offset: 0x40
		private Task <timeoutTask>5__4; //Field offset: 0x48
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x50
		private ConfiguredTaskAwaiter<byte[]> <>u__2; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadAllAsyncInner>d__47 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<byte[]> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public WebResponseStream <>4__this; //Field offset: 0x28
		private long <maximumSize>5__2; //Field offset: 0x30
		private MemoryStream <ms>5__3; //Field offset: 0x38
		private byte[] <buffer>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadAsync>d__40 : T5
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public byte[] buffer; //Field offset: 0x28
		public int offset; //Field offset: 0x30
		public int count; //Field offset: 0x34
		public WebResponseStream <>4__this; //Field offset: 0x38
		private WebCompletionSource <completion>5__2; //Field offset: 0x40
		private int <nbytes>5__3; //Field offset: 0x48
		private Exception <throwMe>5__4; //Field offset: 0x50
		private ConfiguredTaskAwaiter<object> <>u__1; //Field offset: 0x58
		private ConfiguredTaskAwaiter<int> <>u__2; //Field offset: 0x68

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteChunkTrailer>d__40 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebRequestStream <>4__this; //Field offset: 0x20
		private CancellationTokenSource <cts>5__2; //Field offset: 0x28
		private Task <timeoutTask>5__3; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private WebReadStream innerStream; //Field offset: 0x60
	private bool nextReadCalled; //Field offset: 0x68
	private bool bufferedEntireContent; //Field offset: 0x69
	private WebCompletionSource pendingRead; //Field offset: 0x70
	private object locker; //Field offset: 0x78
	private int nestedRead; //Field offset: 0x80
	private bool read_eof; //Field offset: 0x84
	[CompilerGenerated]
	private readonly WebRequestStream <RequestStream>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private WebHeaderCollection <Headers>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private HttpStatusCode <StatusCode>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private string <StatusDescription>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Version <Version>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <KeepAlive>k__BackingField; //Field offset: 0xB0
	internal readonly string ME; //Field offset: 0xB8
	[CompilerGenerated]
	private bool <ChunkedRead>k__BackingField; //Field offset: 0xC0

	public override bool CanRead
	{
		 get { } //Length: 8
	}

	public override bool CanWrite
	{
		 get { } //Length: 8
	}

	private bool ChunkedRead
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private bool ExpectContent
	{
		 get { } //Length: 140
	}

	public WebHeaderCollection Headers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool KeepAlive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public WebRequestStream RequestStream
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HttpStatusCode StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string StatusDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Version Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public WebResponseStream(WebRequestStream request) { }

	private bool CheckAuthHeader(string headerName) { }

	protected override void Close_internal(ref bool disposed) { }

	public override bool get_CanRead() { }

	public override bool get_CanWrite() { }

	[CompilerGenerated]
	private bool get_ChunkedRead() { }

	private bool get_ExpectContent() { }

	[CompilerGenerated]
	public WebHeaderCollection get_Headers() { }

	[CompilerGenerated]
	public bool get_KeepAlive() { }

	[CompilerGenerated]
	public WebRequestStream get_RequestStream() { }

	[CompilerGenerated]
	public HttpStatusCode get_StatusCode() { }

	[CompilerGenerated]
	public string get_StatusDescription() { }

	[CompilerGenerated]
	public Version get_Version() { }

	private WebException GetReadException(WebExceptionStatus status, Exception error, string where) { }

	private bool GetResponse(BufferOffsetSize buffer, ref int pos, ref ReadState state) { }

	private void Initialize(BufferOffsetSize buffer) { }

	[AsyncStateMachine(typeof(<InitReadAsync>d__52))]
	internal Task InitReadAsync(CancellationToken cancellationToken) { }

	private Task<int> ProcessRead(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadAllAsync>d__48))]
	internal Task ReadAllAsync(bool resending, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadAllAsyncInner>d__47))]
	private Task<byte[]> ReadAllAsyncInner(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadAsync>d__40))]
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	private void set_ChunkedRead(bool value) { }

	[CompilerGenerated]
	private void set_Headers(WebHeaderCollection value) { }

	[CompilerGenerated]
	private void set_KeepAlive(bool value) { }

	[CompilerGenerated]
	private void set_StatusCode(HttpStatusCode value) { }

	[CompilerGenerated]
	private void set_StatusDescription(string value) { }

	[CompilerGenerated]
	private void set_Version(Version value) { }

	protected override bool TryReadFromBufferedContent(byte[] buffer, int offset, int count, out int result) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

