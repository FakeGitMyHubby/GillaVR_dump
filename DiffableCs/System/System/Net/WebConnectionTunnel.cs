namespace System.Net;

internal class WebConnectionTunnel
{
	[CompilerGenerated]
	private struct <InitConnection>d__19 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<WebRequestStream> <>t__builder; //Field offset: 0x8
		public WebOperation operation; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public WebConnection <>4__this; //Field offset: 0x30
		private bool <reused>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter<bool> <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__42 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WebConnectionTunnel <>4__this; //Field offset: 0x20
		public Stream stream; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private bool <have_auth>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter<ValueTuple<WebHeaderCollection, byte[], int>> <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum NtlmAuthState : int
	{
		None = null,
		Challenge = null,
		Response = null,
	}

	[CompilerGenerated]
	private readonly HttpWebRequest <Request>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Uri <ConnectUri>k__BackingField; //Field offset: 0x18
	private HttpWebRequest connectRequest; //Field offset: 0x20
	private NtlmAuthState ntlmAuthState; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Success>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <CloseConnection>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private int <StatusCode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <StatusDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string[] <Challenge>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private WebHeaderCollection <Headers>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Version <ProxyVersion>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private byte[] <Data>k__BackingField; //Field offset: 0x58

	public string[] Challenge
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool CloseConnection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Uri ConnectUri
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public WebHeaderCollection Headers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Version ProxyVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public HttpWebRequest Request
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int StatusCode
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

	public bool Success
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public WebConnectionTunnel(HttpWebRequest request, Uri connectUri) { }

	private void FlushContents(Stream stream, int contentLength) { }

	[CompilerGenerated]
	public string[] get_Challenge() { }

	[CompilerGenerated]
	public bool get_CloseConnection() { }

	[CompilerGenerated]
	public Uri get_ConnectUri() { }

	[CompilerGenerated]
	public byte[] get_Data() { }

	[CompilerGenerated]
	public WebHeaderCollection get_Headers() { }

	[CompilerGenerated]
	public Version get_ProxyVersion() { }

	[CompilerGenerated]
	public HttpWebRequest get_Request() { }

	[CompilerGenerated]
	public int get_StatusCode() { }

	[CompilerGenerated]
	public string get_StatusDescription() { }

	[CompilerGenerated]
	public bool get_Success() { }

	[AsyncStateMachine(typeof(<Initialize>d__42))]
	internal Task Initialize(Stream stream, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadHeaders>d__43))]
	private Task<ValueTuple<WebHeaderCollection, byte[], int>> ReadHeaders(Stream stream, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	private void set_Challenge(string[] value) { }

	[CompilerGenerated]
	private void set_CloseConnection(bool value) { }

	[CompilerGenerated]
	private void set_Data(byte[] value) { }

	[CompilerGenerated]
	private void set_Headers(WebHeaderCollection value) { }

	[CompilerGenerated]
	private void set_ProxyVersion(Version value) { }

	[CompilerGenerated]
	private void set_StatusCode(int value) { }

	[CompilerGenerated]
	private void set_StatusDescription(string value) { }

	[CompilerGenerated]
	private void set_Success(bool value) { }

}

