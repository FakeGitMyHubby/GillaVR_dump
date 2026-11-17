namespace Fusion.Sockets.V2;

internal struct Connection
{
	public Peer* Socket; //Field offset: 0x0
	public NetAddress Address; //Field offset: 0x8
	public Channel Game; //Field offset: 0x20
	public Channel GameReliable; //Field offset: 0x70
	public Channel Streaming; //Field offset: 0xC0
	public ushort RecvSequence; //Field offset: 0x110
	public ulong RecvMask; //Field offset: 0x118
	public double RecvTime; //Field offset: 0x120
	public ushort SendSequence; //Field offset: 0x128
	public double SendTime; //Field offset: 0x130
	public List SendWindow; //Field offset: 0x138
	public double NotifyRecvTime; //Field offset: 0x148
	public double NotifySendTime; //Field offset: 0x150
	public NetConnection* V1; //Field offset: 0x158
	public NetPeerGroup* V1Group; //Field offset: 0x160
	public double Rtt; //Field offset: 0x168
	public double RttSmooth; //Field offset: 0x170

	public int SendWindowRemaining
	{
		[IsReadOnly]
		 get { } //Length: 100
	}

	private static void Ack(Connection* connection, Header header) { }

	public static Connection* Alloc() { }

	public static bool CanQueue(Connection* connection, Channel* channel) { }

	private static bool DeliverNotify(INetPeerGroupCallbacks callbacks, Connection* connection, Channel* channel) { }

	public static void Free(ref Connection* connection) { }

	private static void Free(ref Channel channel) { }

	[IsReadOnly]
	public int get_SendWindowRemaining() { }

	private static Channel* GetChannel(Connection* connection, byte id) { }

	private static Channel* GetChannel(Connection* connection, Packet* packet) { }

	[MustUseReturnValue]
	public static PacketQueue Queue(Connection* connection, Channel* channel, nuint userToken, bool progress) { }

	private static void QueueResult(Channel* channel, PacketGroup* group, bool delivered, bool lost) { }

	public static bool Recv(INetPeerGroupCallbacks callbacks, Connection* connection, ref Packet* packet) { }

	private static void RecvNotifyAcks(Connection* connection, ref Packet* packet) { }

	private static bool RecvNotifyData(INetPeerGroupCallbacks callbacks, Connection* connection, ref Packet* packet) { }

	private static bool RecvNotifyData(INetPeerGroupCallbacks callbacks, Connection* connection, Channel* channel, ref Packet* packet) { }

	private static void ReliableDelivered(Connection* connection, Packet* packet, bool notifyDelivered) { }

	private static void ReliableLost(Connection* connection, Packet* packet) { }

	public static int Send(INetSocket socket, Connection* connection) { }

	public static int Send(INetSocket socket, Connection* connection, Channel* channel) { }

	private static void SendPacket(INetSocket socket, Connection* connection, Packet* packet) { }

	private static int SequenceDistance(ushort from, ushort to) { }

	private static void UnreliableDelivered(Connection* connection, ref Packet* packet) { }

	private static void UnreliableLost(Connection* connection, ref Packet* packet) { }

	public static void Update(INetPeerGroupCallbacks callbacks, Connection* connection) { }

	private static void UpdateNotify(INetPeerGroupCallbacks callbacks, Connection* connection, Channel* channel) { }

}

