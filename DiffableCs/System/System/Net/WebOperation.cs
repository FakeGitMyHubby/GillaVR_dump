namespace System.Net;

internal class WebOperation
{
	[CompilerGenerated]
	private struct <GetRequestStream>d__50 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Stream> <>t__builder; //Field offset: 0x8
		public WebOperation <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<WebRequestStream> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadHeaders>d__43 : T4
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ValueTuple<WebHeaderCollection, byte[], int>> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public Stream stream; //Field offset: 0x28
		public WebConnectionTunnel <>4__this; //Field offset: 0x30
		private byte[] <retBuffer>5__2; //Field offset: 0x38
		private int <status>5__3; //Field offset: 0x40
		private byte[] <buffer>5__4; //Field offset: 0x48
		private MemoryStream <ms>5__5; //Field offset: 0x50
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x58

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly HttpWebRequest <Request>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private WebConnection <Connection>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ServicePoint <ServicePoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BufferOffsetSize <WriteBuffer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsNtlmChallenge>k__BackingField; //Field offset: 0x30
	internal readonly int ID; //Field offset: 0x34
	private CancellationTokenSource cts; //Field offset: 0x38
	private WebCompletionSource<WebRequestStream> requestTask; //Field offset: 0x40
	private WebCompletionSource<WebRequestStream> requestWrittenTask; //Field offset: 0x48
	private WebCompletionSource<WebResponseStream> responseTask; //Field offset: 0x50
	private WebCompletionSource<ValueTuple<bool, WebOperation>> finishedTask; //Field offset: 0x58
	private WebRequestStream writeStream; //Field offset: 0x60
	private WebResponseStream responseStream; //Field offset: 0x68
	private ExceptionDispatchInfo disposedInfo; //Field offset: 0x70
	private ExceptionDispatchInfo closedInfo; //Field offset: 0x78
	private WebOperation priorityRequest; //Field offset: 0x80
	private int requestSent; //Field offset: 0x88
	private int finished; //Field offset: 0x8C

	public bool Aborted
	{
		 get { } //Length: 80
	}

	public bool Closed
	{
		 get { } //Length: 44
	}

	public WebConnection Connection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal WebCompletionSource<ValueTuple<bool, WebOperation>> Finished
	{
		 get { } //Length: 8
	}

	public bool IsNtlmChallenge
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal string ME
	{
		 get { } //Length: 8
	}

	public HttpWebRequest Request
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ServicePoint ServicePoint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BufferOffsetSize WriteBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WebRequestStream WriteStream
	{
		 get { } //Length: 24
	}

	public WebOperation(HttpWebRequest request, BufferOffsetSize writeBuffer, bool isNtlmChallenge, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	private void <RegisterRequest>b__48_0() { }

	public void Abort() { }

	internal ExceptionDispatchInfo CheckDisposed(CancellationToken cancellationToken) { }

	private ExceptionDispatchInfo CheckThrowDisposed(bool throwIt, ref ExceptionDispatchInfo field) { }

	public void Close() { }

	internal void CompleteRequestWritten(WebRequestStream stream, Exception error = null) { }

	internal void Finish(bool ok, Exception error = null) { }

	public bool get_Aborted() { }

	public bool get_Closed() { }

	[CompilerGenerated]
	public WebConnection get_Connection() { }

	internal WebCompletionSource<ValueTuple<bool, WebOperation>> get_Finished() { }

	[CompilerGenerated]
	public bool get_IsNtlmChallenge() { }

	internal string get_ME() { }

	[CompilerGenerated]
	public HttpWebRequest get_Request() { }

	[CompilerGenerated]
	public ServicePoint get_ServicePoint() { }

	[CompilerGenerated]
	public BufferOffsetSize get_WriteBuffer() { }

	public WebRequestStream get_WriteStream() { }

	[AsyncStateMachine(typeof(<GetRequestStream>d__50))]
	public Task<Stream> GetRequestStream() { }

	internal Task<WebRequestStream> GetRequestStreamInternal() { }

	public Task<WebResponseStream> GetResponseStream() { }

	internal void RegisterRequest(ServicePoint servicePoint, WebConnection connection) { }

	[AsyncStateMachine(typeof(<Run>d__58))]
	internal void Run() { }

	[CompilerGenerated]
	private void set_Connection(WebConnection value) { }

	[CompilerGenerated]
	private void set_ServicePoint(ServicePoint value) { }

	private void SetCanceled() { }

	private ValueTuple<ExceptionDispatchInfo, bool> SetDisposed(ref ExceptionDispatchInfo field) { }

	private void SetError(Exception error) { }

	public void SetPriorityRequest(WebOperation operation) { }

	internal void ThrowIfClosedOrDisposed(CancellationToken cancellationToken) { }

	internal void ThrowIfClosedOrDisposed() { }

	internal void ThrowIfDisposed() { }

	internal void ThrowIfDisposed(CancellationToken cancellationToken) { }

	public Task WaitUntilRequestWritten() { }

}

