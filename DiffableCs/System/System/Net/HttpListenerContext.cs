namespace System.Net;

public sealed class HttpListenerContext
{
	private HttpListenerRequest request; //Field offset: 0x10
	private HttpListenerResponse response; //Field offset: 0x18
	private IPrincipal user; //Field offset: 0x20
	private HttpConnection cnc; //Field offset: 0x28
	private string error; //Field offset: 0x30
	private int err_status; //Field offset: 0x38
	internal HttpListener Listener; //Field offset: 0x40

	internal HttpConnection Connection
	{
		 get { } //Length: 8
	}

	internal string ErrorMessage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int ErrorStatus
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool HaveError
	{
		 get { } //Length: 16
	}

	public HttpListenerRequest Request
	{
		 get { } //Length: 8
	}

	public HttpListenerResponse Response
	{
		 get { } //Length: 8
	}

	public IPrincipal User
	{
		 get { } //Length: 8
	}

	internal HttpListenerContext(HttpConnection cnc) { }

	internal HttpListenerContext() { }

	[MonoTODO]
	public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval, ArraySegment<byte> internalBuffer) { }

	[MonoTODO]
	public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol) { }

	[MonoTODO]
	public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, TimeSpan keepAliveInterval) { }

	[MonoTODO]
	public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval) { }

	internal HttpConnection get_Connection() { }

	internal string get_ErrorMessage() { }

	internal int get_ErrorStatus() { }

	internal bool get_HaveError() { }

	public HttpListenerRequest get_Request() { }

	public HttpListenerResponse get_Response() { }

	public IPrincipal get_User() { }

	internal void ParseAuthentication(AuthenticationSchemes expectedSchemes) { }

	internal IPrincipal ParseBasicAuthentication(string authData) { }

	internal void set_ErrorMessage(string value) { }

	internal void set_ErrorStatus(int value) { }

}

