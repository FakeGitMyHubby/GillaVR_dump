namespace System.Net;

internal class WebConnectionTunnel
{
	private struct <InitConnection>d__19 : IEquatable<T>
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

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <Initialize>d__42 : IEquatable<T>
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

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum NtlmAuthState : int
	{
		None = null,
		Challenge = null,
		Response = null,
	}

	private readonly HttpWebRequest <Request>k__BackingField; //Field offset: 0x10
	private readonly Uri <ConnectUri>k__BackingField; //Field offset: 0x18
	private HttpWebRequest connectRequest; //Field offset: 0x20
	private NtlmAuthState ntlmAuthState; //Field offset: 0x28
	private bool <Success>k__BackingField; //Field offset: 0x2C
	private bool <CloseConnection>k__BackingField; //Field offset: 0x2D
	private int <StatusCode>k__BackingField; //Field offset: 0x30
	private string <StatusDescription>k__BackingField; //Field offset: 0x38
	private string[] <Challenge>k__BackingField; //Field offset: 0x40
	private WebHeaderCollection <Headers>k__BackingField; //Field offset: 0x48
	private Version <ProxyVersion>k__BackingField; //Field offset: 0x50
	private byte[] <Data>k__BackingField; //Field offset: 0x58

	public string[] Challenge
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool CloseConnection
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Uri ConnectUri
	{
		 get { } //Length: 8
	}

	public byte[] Data
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public WebHeaderCollection Headers
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Version ProxyVersion
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public HttpWebRequest Request
	{
		 get { } //Length: 8
	}

	public int StatusCode
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string StatusDescription
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Success
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public WebConnectionTunnel(HttpWebRequest request, Uri connectUri) { }

	private void FlushContents(Stream stream, int contentLength) { }

	public string[] get_Challenge() { }

	public bool get_CloseConnection() { }

	public Uri get_ConnectUri() { }

	public byte[] get_Data() { }

	public WebHeaderCollection get_Headers() { }

	public Version get_ProxyVersion() { }

	public HttpWebRequest get_Request() { }

	public int get_StatusCode() { }

	public string get_StatusDescription() { }

	public bool get_Success() { }

	internal Task Initialize(Stream stream, CancellationToken cancellationToken) { }

	private Task<ValueTuple<WebHeaderCollection, byte[], int>> ReadHeaders(Stream stream, CancellationToken cancellationToken) { }

	private void set_Challenge(string[] value) { }

	private void set_CloseConnection(bool value) { }

	private void set_Data(byte[] value) { }

	private void set_Headers(WebHeaderCollection value) { }

	private void set_ProxyVersion(Version value) { }

	private void set_StatusCode(int value) { }

	private void set_StatusDescription(string value) { }

	private void set_Success(bool value) { }

}

