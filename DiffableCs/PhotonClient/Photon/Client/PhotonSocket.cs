namespace Photon.Client;

public abstract class PhotonSocket
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass129_0
	{
		public PeerBase <>4__this; //Field offset: 0x10
		public StatusCode statusValue; //Field offset: 0x18

		public <>c__DisplayClass129_0() { }

		internal void <EnqueueStatusCallback>b__0() { }

	}

	protected internal PeerBase peerBase; //Field offset: 0x10
	protected readonly ConnectionProtocol Protocol; //Field offset: 0x18
	public bool PollReceive; //Field offset: 0x19
	private PhotonSocketState stateField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <SocketErrorCode>k__BackingField; //Field offset: 0x20
	public string ConnectAddress; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <ServerAddress>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <ProxyServerAddress>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <ServerIpAddress>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <ServerPort>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <AddressResolvedAsIpv6>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <UrlProtocol>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <UrlPath>k__BackingField; //Field offset: 0x58

	public bool AddressResolvedAsIpv6
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected internal set { } //Length: 8
	}

	public bool Connected
	{
		 get { } //Length: 28
	}

	protected IPhotonPeerListener Listener
	{
		 get { } //Length: 24
	}

	protected LogLevel LogLevel
	{
		 get { } //Length: 24
	}

	protected internal int MTU
	{
		 get { } //Length: 24
	}

	public string ProxyServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	protected internal string SerializationProtocol
	{
		 get { } //Length: 260
	}

	public string ServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public string ServerIpAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public int ServerPort
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public int SocketErrorCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public PhotonSocketState State
	{
		 get { } //Length: 24
		protected set { } //Length: 36
	}

	public string UrlPath
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public string UrlProtocol
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public PhotonSocket(PeerBase peerBase) { }

	[CompilerGenerated]
	private void <HandleException>b__58_0() { }

	private int AddressSortComparer(IPAddress x, IPAddress y) { }

	public virtual bool Connect() { }

	public abstract bool Disconnect() { }

	public void EnqueueDebugReturn(LogLevel logLevel, string message) { }

	[CompilerGenerated]
	public bool get_AddressResolvedAsIpv6() { }

	public bool get_Connected() { }

	protected IPhotonPeerListener get_Listener() { }

	protected LogLevel get_LogLevel() { }

	protected internal int get_MTU() { }

	[CompilerGenerated]
	public string get_ProxyServerAddress() { }

	protected internal string get_SerializationProtocol() { }

	[CompilerGenerated]
	public string get_ServerAddress() { }

	[CompilerGenerated]
	public string get_ServerIpAddress() { }

	[CompilerGenerated]
	public int get_ServerPort() { }

	[CompilerGenerated]
	public int get_SocketErrorCode() { }

	public PhotonSocketState get_State() { }

	[CompilerGenerated]
	public string get_UrlPath() { }

	[CompilerGenerated]
	public string get_UrlProtocol() { }

	protected internal IPAddress[] GetIpAddresses(string hostname) { }

	protected internal void HandleException(StatusCode statusCode) { }

	public void HandleReceivedDatagram(byte[] inBuffer, int length, bool willBeReused) { }

	private bool IpAddressTryParse(string strIP, out IPAddress address) { }

	public abstract PhotonSocketError Receive(out byte[] data) { }

	public bool ReportDebugOfLevel(LogLevel levelOfMessage) { }

	public abstract PhotonSocketError Send(byte[] data, int length) { }

	[CompilerGenerated]
	protected internal void set_AddressResolvedAsIpv6(bool value) { }

	[CompilerGenerated]
	protected void set_ProxyServerAddress(string value) { }

	[CompilerGenerated]
	protected void set_ServerAddress(string value) { }

	[CompilerGenerated]
	protected void set_ServerIpAddress(string value) { }

	[CompilerGenerated]
	protected void set_ServerPort(int value) { }

	[CompilerGenerated]
	protected void set_SocketErrorCode(int value) { }

	protected void set_State(PhotonSocketState value) { }

	[CompilerGenerated]
	protected void set_UrlPath(string value) { }

	[CompilerGenerated]
	protected void set_UrlProtocol(string value) { }

	protected internal bool TryParseAddress(string url, out string host, out ushort port, out string scheme, out string absolutePath) { }

}

