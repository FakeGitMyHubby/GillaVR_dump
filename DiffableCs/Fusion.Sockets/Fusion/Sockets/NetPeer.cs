namespace Fusion.Sockets;

public struct NetPeer
{
	public const int DEFAULT_HEADERS = null; //Field offset: 0x0
	public const int MAX_MTU_BYTES_TOTAL = null; //Field offset: 0x0
	public const int MAX_MTU_BYTES_PAYLOAD = null; //Field offset: 0x0
	public const int MAX_MTU_BITS_PAYLOAD = null; //Field offset: 0x0
	public const int MAX_PACKET_BYTES_PAYLOAD = null; //Field offset: 0x0
	public const int MAX_PACKET_BYTES_TOTAL = null; //Field offset: 0x0
	internal const int FRAG_MAX_COUNT = null; //Field offset: 0x0
	private const int STATE_RUNNING = null; //Field offset: 0x0
	private const int STATE_SHUTDOWN = null; //Field offset: 0x0
	private int _state; //Field offset: 0x0
	private NetConfig _config; //Field offset: 0x8
	private Timer _recvTimer; //Field offset: 0x108
	private byte* _fragmentBuffer; //Field offset: 0x120
	internal NetSocket _socket; //Field offset: 0x128
	private NetAddress _address; //Field offset: 0x130
	private NetBitBufferStack _sendStack; //Field offset: 0x148
	private NetPeerGroup* _groups; //Field offset: 0x160
	private NetPeerGroupMap* _groupsMap; //Field offset: 0x168
	private int* _groupsAssigned; //Field offset: 0x170
	private NetCommandRefused* _refusedCommand; //Field offset: 0x178
	private NetBitBuffer* _recv; //Field offset: 0x180
	private NetBitBufferBlock* _recvBlock; //Field offset: 0x188
	internal Peer* V2; //Field offset: 0x190
	private Timer _delayedClock; //Field offset: 0x198
	private List _delayedPackets; //Field offset: 0x1B0

	public NetAddress Address
	{
		[IsReadOnly]
		 get { } //Length: 20
	}

	public NetConfig Config
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public int GroupCount
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public bool IsShutdown
	{
		[IsReadOnly]
		 get { } //Length: 28
	}

	public static void Destroy(NetPeer* p, INetSocket socket, INetPeerGroupCallbacks callbacks) { }

	private static void DestroySocket(NetPeer* p, INetSocket socket, INetPeerGroupCallbacks callbacks) { }

	private static short FindGroupWithLeastAssignedAddresses(NetPeer* p) { }

	[IsReadOnly]
	public NetAddress get_Address() { }

	[IsReadOnly]
	public NetConfig get_Config() { }

	[IsReadOnly]
	public int get_GroupCount() { }

	[IsReadOnly]
	public bool get_IsShutdown() { }

	public static NetConfig* GetConfigPointer(NetPeer* p) { }

	public static NetPeerGroup* GetGroup(NetPeer* p, int index) { }

	public static int GetGroupAssignedAddressCount(NetPeer* p, int group) { }

	public static int GetMappedAddressCount(NetPeer* p) { }

	public static void Initialize(NetPeer* p, NetConfig config, INetSocket socket) { }

	public static NetPeer* Initialize(NetConfig config, INetSocket socket) { }

	public static void Recv(NetPeer* p, INetSocket socket, Random rng) { }

	public static void Recv(NetPeer* p, INetSocket socket, bool* work, Random rng) { }

	private static bool RecvBufferAvailable(NetPeer* p) { }

	private static void RecvBufferPushToGroup(NetPeer* p, INetSocket socket, Random rng) { }

	private static void RecvDelayed(NetPeer* p, INetSocket socket, bool* work, Random rng) { }

	private static bool RecvExpired(NetPeer* p) { }

	private static void RecvInternal(NetPeer* p, INetSocket socket, bool* work, Random rng) { }

	public static void RemapAddress(NetPeer* p, NetAddress oldAddress, NetAddress newAddress) { }

	public static int Send(NetPeer* p, INetSocket socket, bool* work) { }

	public static int Send(NetPeer* p, INetSocket socket) { }

	private static int SendFromStack(NetPeer* p, INetSocket socket, bool* work) { }

	private static int SendInternal(NetPeer* p, INetSocket socket, bool* work) { }

	public static void Update(NetPeer* p, INetSocket socket, bool* work, Random rng) { }

	public static void Update(NetPeer* p, INetSocket socket, Random rng) { }

}

