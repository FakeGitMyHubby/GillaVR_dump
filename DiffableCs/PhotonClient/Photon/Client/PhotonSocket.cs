namespace Photon.Client;

public abstract class PhotonSocket
{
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
	private int <SocketErrorCode>k__BackingField; //Field offset: 0x20
	public string ConnectAddress; //Field offset: 0x28
	private string <ServerAddress>k__BackingField; //Field offset: 0x30
	private string <ProxyServerAddress>k__BackingField; //Field offset: 0x38
	private string <ServerIpAddress>k__BackingField; //Field offset: 0x40
	private int <ServerPort>k__BackingField; //Field offset: 0x48
	private bool <AddressResolvedAsIpv6>k__BackingField; //Field offset: 0x4C
	private string <UrlProtocol>k__BackingField; //Field offset: 0x50
	private string <UrlPath>k__BackingField; //Field offset: 0x58

	public bool AddressResolvedAsIpv6
	{
		 get { } //Length: 8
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
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	protected internal string SerializationProtocol
	{
		 get { } //Length: 260
	}

	public string ServerAddress
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public string ServerIpAddress
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int ServerPort
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int SocketErrorCode
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public PhotonSocketState State
	{
		 get { } //Length: 24
		protected set { } //Length: 36
	}

	public string UrlPath
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public string UrlProtocol
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public PhotonSocket(PeerBase peerBase) { }

	private void <HandleException>b__58_0() { }

	private int AddressSortComparer(IPAddress x, IPAddress y) { }

	public virtual bool Connect() { }

	public abstract bool Disconnect() { }

	public void EnqueueDebugReturn(LogLevel logLevel, string message) { }

	public bool get_AddressResolvedAsIpv6() { }

	public bool get_Connected() { }

	protected IPhotonPeerListener get_Listener() { }

	protected LogLevel get_LogLevel() { }

	protected internal int get_MTU() { }

	public string get_ProxyServerAddress() { }

	protected internal string get_SerializationProtocol() { }

	public string get_ServerAddress() { }

	public string get_ServerIpAddress() { }

	public int get_ServerPort() { }

	public int get_SocketErrorCode() { }

	public PhotonSocketState get_State() { }

	public string get_UrlPath() { }

	public string get_UrlProtocol() { }

	protected internal IPAddress[] GetIpAddresses(string hostname) { }

	protected internal void HandleException(StatusCode statusCode) { }

	public void HandleReceivedDatagram(byte[] inBuffer, int length, bool willBeReused) { }

	private bool IpAddressTryParse(string strIP, out IPAddress address) { }

	public abstract PhotonSocketError Receive(out byte[] data) { }

	public bool ReportDebugOfLevel(LogLevel levelOfMessage) { }

	public abstract PhotonSocketError Send(byte[] data, int length) { }

	protected internal void set_AddressResolvedAsIpv6(bool value) { }

	protected void set_ProxyServerAddress(string value) { }

	protected void set_ServerAddress(string value) { }

	protected void set_ServerIpAddress(string value) { }

	protected void set_ServerPort(int value) { }

	protected void set_SocketErrorCode(int value) { }

	protected void set_State(PhotonSocketState value) { }

	protected void set_UrlPath(string value) { }

	protected void set_UrlProtocol(string value) { }

	protected internal bool TryParseAddress(string url, out string host, out ushort port, out string scheme, out string absolutePath) { }

}

