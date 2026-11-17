namespace System.Net.WebSockets;

public sealed class ClientWebSocket : WebSocket
{
	[CompilerGenerated]
	private struct <EnsureBufferContainsAsync>d__71 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ManagedWebSocket <>4__this; //Field offset: 0x20
		public int minimumRequiredBytes; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public bool throwOnPrematureClosure; //Field offset: 0x38
		private ConfiguredValueTaskAwaiter<int> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal sealed class DefaultWebProxy : T5
	{
		[CompilerGenerated]
		private static readonly DefaultWebProxy <Instance>k__BackingField; //Field offset: 0x0

		public ICredentials Credentials
		{
			 get { } //Length: 56
			 set { } //Length: 56
		}

		public static DefaultWebProxy Instance
		{
			[CompilerGenerated]
			 get { } //Length: 88
		}

		private static DefaultWebProxy() { }

		public DefaultWebProxy() { }

		public ICredentials get_Credentials() { }

		[CompilerGenerated]
		public static DefaultWebProxy get_Instance() { }

		public Uri GetProxy(Uri destination) { }

		public bool IsBypassed(Uri host) { }

		public void set_Credentials(ICredentials value) { }

	}

	private enum InternalState : int
	{
		Created = null,
		Connecting = null,
		Connected = null,
		Disposed = null,
	}

	private readonly ClientWebSocketOptions _options; //Field offset: 0x10
	private WebSocketHandle _innerWebSocket; //Field offset: 0x18
	private int _state; //Field offset: 0x20

	public override Nullable<WebSocketCloseStatus> CloseStatus
	{
		 get { } //Length: 140
	}

	public override string CloseStatusDescription
	{
		 get { } //Length: 140
	}

	public ClientWebSocketOptions Options
	{
		 get { } //Length: 8
	}

	public override WebSocketState State
	{
		 get { } //Length: 168
	}

	public ClientWebSocket() { }

	public override void Abort() { }

	public override Task CloseAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken) { }

	public override Task CloseOutputAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken) { }

	public Task ConnectAsync(Uri uri, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ConnectAsyncCore>d__16))]
	private Task ConnectAsyncCore(Uri uri, CancellationToken cancellationToken) { }

	public override void Dispose() { }

	public override Nullable<WebSocketCloseStatus> get_CloseStatus() { }

	public override string get_CloseStatusDescription() { }

	public ClientWebSocketOptions get_Options() { }

	public override WebSocketState get_State() { }

	public override Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancellationToken) { }

	public override Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken) { }

	private void ThrowIfNotConnected() { }

}

