namespace Fusion.Sockets;

public struct NetPeerGroup
{
	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	internal struct List : T, IEnumerable<ValueTuple<Ray, Camera, bool>>
	{
		public struct Iterator
		{
			private NetConnectionMap* _map; //Field offset: 0x0
			private int _index; //Field offset: 0x8
			private int _count; //Field offset: 0xC

			public NetConnection* Current
			{
				[IsReadOnly]
				 get { } //Length: 64
			}

			public bool IsValid
			{
				[IsReadOnly]
				 get { } //Length: 32
			}

			public Iterator(NetConnectionMap* map) { }

			[IsReadOnly]
			public NetConnection* get_Current() { }

			[IsReadOnly]
			public bool get_IsValid() { }

			public bool Next() { }

		}

		private int _count; //Field offset: 0x0
		public NetDelayedPacket* Head; //Field offset: 0x8

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsEmpty
		{
			 get { } //Length: 16
		}

		public NetDelayedPacket* Tail
		{
			 get { } //Length: 24
		}

		public void AddFirst(NetDelayedPacket* item) { }

		public void AddLast(NetDelayedPacket* item) { }

		public void FreeAll() { }

		private void Fusion.IIntrusiveLinkedList.CopyTo(Array array, int index) { }

		public int get_Count() { }

		public bool get_IsEmpty() { }

		public NetDelayedPacket* get_Tail() { }

		public bool IsInListSlow(NetDelayedPacket* item) { }

		public NetDelayedPacket* Next(NetDelayedPacket* item) { }

		public NetDelayedPacket* Prev(NetDelayedPacket* item) { }

		public bool Remove(NetDelayedPacket* item) { }

		public NetDelayedPacket* RemoveFirst() { }

		public NetDelayedPacket*[] ToArray() { }

		public bool TryPeekFirst(out NetDelayedPacket* result) { }

		public bool TryRemoveFirst(out NetDelayedPacket* result) { }

		private void ValidateNodeClear(NetDelayedPacket* item) { }

		private void ValidateNodeSet(NetDelayedPacket* item) { }

	}

	private const double RELIABLE_SEND_INTERVAL = null; //Field offset: 0x0
	private NetPeer* _peer; //Field offset: 0x0
	private short _group; //Field offset: 0x8
	internal Timer _clock; //Field offset: 0x10
	private NetConfig _config; //Field offset: 0x28
	private uint _counter; //Field offset: 0x128
	private nint _sendHead; //Field offset: 0x130
	private nint _recvHead; //Field offset: 0x138
	private NetBitBufferStack _recvStack; //Field offset: 0x140
	private NetBitBufferBlock* _sendBlock; //Field offset: 0x158
	private NetConnectionMap* _connectionsMap; //Field offset: 0x160
	private PendingAddress* _pendingAddresses; //Field offset: 0x168
	private int _pendingAddressCount; //Field offset: 0x170
	internal double ReliableSendInterval; //Field offset: 0x178

	public int ConnectionCount
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public int Group
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public double Time
	{
		[IsReadOnly]
		 get { } //Length: 196
	}

	private static NetConnection* AllocateConnection(NetPeerGroup* g, NetAddress address, byte[] token, byte[] uniqueId, out NetAddress remappedFrom) { }

	public static void ChangeConnectionAddressDuringConnecting(NetPeerGroup* g, NetConnection* c, NetAddress newAddress) { }

	private static void ChangeConnectionStatus(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetConnectionStatus status) { }

	public static void Connect(NetPeerGroup* g, NetAddress address, byte[] token, byte[] uniqueId = null) { }

	public static void Connect(NetPeerGroup* g, string ip, ushort port, byte[] token, byte[] uniqueId = null) { }

	public static Iterator ConnectionIterator(NetPeerGroup* g) { }

	public static void Disconnect(NetPeerGroup* g, NetConnection* c, byte[] token) { }

	internal static void DisconnectInternal(NetPeerGroup* g, NetConnection* c, NetDisconnectReason reason = null, byte[] token = null) { }

	internal static void Dispose(NetPeerGroup* g, INetPeerGroupCallbacks callbacks) { }

	[IsReadOnly]
	public int get_ConnectionCount() { }

	[IsReadOnly]
	public int get_Group() { }

	[IsReadOnly]
	public double get_Time() { }

	public static double GetConnectionIdleTime(NetPeerGroup* g, NetConnection* c) { }

	private static bool GetConnectionSendBuffer(NetPeerGroup* g, NetConnection* c, out NetBitBuffer* b) { }

	public static bool GetNotifyDataBuffer(NetPeerGroup* g, NetConnection* c, out NetBitBuffer* b) { }

	public static bool GetUnreliableDataBuffer(NetPeerGroup* g, NetConnection* c, out NetBitBuffer* b) { }

	private static void HandleCommandAccepted(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetCommandAccepted cmd) { }

	private static void HandleCommandConnect(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetCommandConnect cmd) { }

	private static void HandleCommandDisconnect(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetCommandDisconnect cmd) { }

	private static void HandleCommandRefused(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetCommandRefused cmd) { }

	private static void HandleCommandRejoin(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetCommandRejoin cmd) { }

	private static void HandlePacket(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetBitBuffer* b) { }

	private static void HandlePacketCommand(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetBitBuffer* b) { }

	private static void HandlePacketUnconnected(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetBitBuffer* b) { }

	private static void HandlePacketUnreliableData(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetBitBuffer* b) { }

	private static void HandleV2Packet(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, NetBitBuffer* b) { }

	internal static void Initialize(short groupIndex, NetPeerGroup* g, NetPeer* p, NetConfig config) { }

	internal static nint PopSendHead(NetPeerGroup* g) { }

	internal static void PushOnRecvHead(NetPeerGroup* g, NetBitBuffer* b) { }

	private static void QueueAddressUnmap(NetPeerGroup* g, NetAddress address) { }

	private static void QueueAddressUnmap(NetPeerGroup* g, NetConnection* c) { }

	private static int Receive(NetPeerGroup* g, INetPeerGroupCallbacks cb) { }

	internal static void RejoinInternal(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c, string sessionId) { }

	private static void ReleaseConnection(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c) { }

	private static void RemovePendingAddress(NetPeerGroup* g, NetAddress address) { }

	private static void RemovePendingAddressAt(NetPeerGroup* g, int index) { }

	public static void RequestRejoin(NetPeerGroup* g, NetConnection* c, string sessionId) { }

	private static void Send(NetPeerGroup* g, NetConnection* c, NetBitBuffer* b) { }

	private static bool SendCommand(NetPeerGroup* g, NetConnection* c, T cmd) { }

	private static void SendCommandConnect(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c) { }

	private static bool SendCommandUnconnected(NetPeerGroup* g, NetAddress address, T cmd) { }

	public static void SendReliable(NetPeerGroup* g, NetConnection* c, ReadOnlySpan<byte> data1, ReadOnlySpan<byte> data2, bool progress = null) { }

	public static void SendReliable(NetPeerGroup* g, NetConnection* c, ReadOnlySpan<byte> data, bool progress = null) { }

	private static void SendUnconnected(NetPeerGroup* g, NetBitBuffer* b) { }

	public static bool SendUnconnectedData(NetPeerGroup* g, NetAddress address, void* data, int dataLength) { }

	public static bool SendUnreliableDataBuffer(NetPeerGroup* g, NetConnection* c, NetBitBuffer* b) { }

	private static void TrackPendingAddress(NetPeerGroup* g, NetAddress address) { }

	public static bool TryGetConnectionByIndex(NetPeerGroup* g, int index, out NetConnection* connection) { }

	public static int Update(NetPeerGroup* g, INetPeerGroupCallbacks cb) { }

	private static void UpdateConnected(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c) { }

	private static void UpdateConnecting(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c) { }

	private static void UpdateConnections(NetPeerGroup* g, INetPeerGroupCallbacks cb) { }

	private static void UpdateDisconnected(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c) { }

	private static void UpdatePendingAddresses(NetPeerGroup* g) { }

	private static void UpdateShutdown(NetPeerGroup* g, INetPeerGroupCallbacks cb, NetConnection* c) { }

	private static void WriteAddressUnmap(NetBitBuffer* b) { }

}

