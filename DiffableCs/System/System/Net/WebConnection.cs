namespace System.Net;

internal class WebConnection : T4
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPEndPoint, AsyncCallback, object, IAsyncResult> <>9__16_0; //Field offset: 0x8
		public static Action<IAsyncResult> <>9__16_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IAsyncResult <Connect>b__16_0(IPEndPoint targetEndPoint, AsyncCallback callback, object state) { }

		internal void <Connect>b__16_1(IAsyncResult asyncResult) { }

	}

	[CompilerGenerated]
	private struct <Connect>d__16 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebConnection <>4__this; //Field offset: 0x20
		public WebOperation operation; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private Exception <connectException>5__2; //Field offset: 0x38
		private IPAddress[] <>7__wrap2; //Field offset: 0x40
		private int <>7__wrap3; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateStream>d__18 : T4
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public WebConnection <>4__this; //Field offset: 0x20
		public WebOperation operation; //Field offset: 0x28
		public bool reused; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private NetworkStream <stream>5__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		private ConfiguredTaskAwaiter<Stream> <>u__2; //Field offset: 0x58

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForCompletion>d__15 : T4
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public WebCompletionSource<T> <>4__this; //Field offset: 0x0
		private ConfiguredTaskAwaiter<Result<T>> <>u__1; //Field offset: 0x0

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private NetworkCredential ntlm_credentials; //Field offset: 0x10
	private bool ntlm_authenticated; //Field offset: 0x18
	private bool unsafe_sharing; //Field offset: 0x19
	private Stream networkStream; //Field offset: 0x20
	private Socket socket; //Field offset: 0x28
	private MonoTlsStream monoTlsStream; //Field offset: 0x30
	private WebConnectionTunnel tunnel; //Field offset: 0x38
	private int disposed; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ServicePoint <ServicePoint>k__BackingField; //Field offset: 0x48
	internal readonly int ID; //Field offset: 0x50
	private DateTime idleSince; //Field offset: 0x58
	private WebOperation currentOperation; //Field offset: 0x60

	public bool Busy
	{
		 get { } //Length: 16
	}

	public bool Closed
	{
		 get { } //Length: 16
	}

	public DateTime IdleSince
	{
		 get { } //Length: 8
	}

	internal bool NtlmAuthenticated
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal NetworkCredential NtlmCredential
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ServicePoint ServicePoint
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal bool UnsafeAuthenticatedConnectionSharing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public WebConnection(ServicePoint sPoint) { }

	private bool CanReuse() { }

	internal bool CanReuseConnection(WebOperation operation) { }

	private bool CheckReusable() { }

	private void Close(bool reset) { }

	private void CloseSocket() { }

	[AsyncStateMachine(typeof(<Connect>d__16))]
	private Task Connect(WebOperation operation, CancellationToken cancellationToken) { }

	public bool Continue(WebOperation next) { }

	[AsyncStateMachine(typeof(<CreateStream>d__18))]
	private Task<bool> CreateStream(WebOperation operation, bool reused, CancellationToken cancellationToken) { }

	[Conditional("MONO_WEB_DEBUG")]
	internal static void Debug(string message, object[] args) { }

	[Conditional("MONO_WEB_DEBUG")]
	internal static void Debug(string message) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	public bool get_Busy() { }

	public bool get_Closed() { }

	public DateTime get_IdleSince() { }

	internal bool get_NtlmAuthenticated() { }

	internal NetworkCredential get_NtlmCredential() { }

	[CompilerGenerated]
	public ServicePoint get_ServicePoint() { }

	internal bool get_UnsafeAuthenticatedConnectionSharing() { }

	internal static WebException GetException(WebExceptionStatus status, Exception error) { }

	[AsyncStateMachine(typeof(<InitConnection>d__19))]
	internal Task<WebRequestStream> InitConnection(WebOperation operation, CancellationToken cancellationToken) { }

	private bool PrepareSharingNtlm(WebOperation operation) { }

	internal static bool ReadLine(byte[] buffer, ref int start, int max, ref string output) { }

	private void Reset() { }

	private void ResetNtlm() { }

	internal void set_NtlmAuthenticated(bool value) { }

	internal void set_NtlmCredential(NetworkCredential value) { }

	internal void set_UnsafeAuthenticatedConnectionSharing(bool value) { }

	public bool StartOperation(WebOperation operation, bool reused) { }

}

