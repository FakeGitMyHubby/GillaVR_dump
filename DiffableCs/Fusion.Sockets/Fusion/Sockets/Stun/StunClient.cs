namespace Fusion.Sockets.Stun;

internal static class StunClient
{
	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	internal struct List : IEnumerable<AchievementDefinition>, T
	{
		[DebuggerTypeProxy(typeof(DebuggerProxy))]
		internal struct List : IEnumerable<T[]>, T
		{
			[IsByRefLike]
			[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
			public struct ResetPoint
			{
				private int _offset; //Field offset: 0x0
				private WriteBuffer _buffer; //Field offset: 0x8

				public int Offset
				{
					[IsReadOnly]
					 get { } //Length: 8
				}

				public ResetPoint(WriteBuffer buffer) { }

				[IsReadOnly]
				public int get_Offset() { }

				public void Use() { }

			}

			private int _count; //Field offset: 0x0
			public Packet* Head; //Field offset: 0x8

			public int Count
			{
				 get { } //Length: 8
			}

			public bool IsEmpty
			{
				 get { } //Length: 16
			}

			public Packet* Tail
			{
				 get { } //Length: 24
			}

			public void AddFirst(Packet* item) { }

			public void AddLast(Packet* item) { }

			public void FreeAll() { }

			private void Fusion.IIntrusiveLinkedList.CopyTo(Array array, int index) { }

			public int get_Count() { }

			public bool get_IsEmpty() { }

			public Packet* get_Tail() { }

			public bool IsInListSlow(Packet* item) { }

			public Packet* Next(Packet* item) { }

			public Packet* Prev(Packet* item) { }

			public bool Remove(Packet* item) { }

			public Packet* RemoveFirst() { }

			public Packet*[] ToArray() { }

			public bool TryPeekFirst(out Packet* result) { }

			public bool TryRemoveFirst(out Packet* result) { }

			private void ValidateNodeClear(Packet* item) { }

			private void ValidateNodeSet(Packet* item) { }

		}

		private int _count; //Field offset: 0x0
		public PacketGroup* Head; //Field offset: 0x8

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsEmpty
		{
			 get { } //Length: 16
		}

		public PacketGroup* Tail
		{
			 get { } //Length: 24
		}

		public void AddFirst(PacketGroup* item) { }

		public void AddLast(PacketGroup* item) { }

		public void FreeAll() { }

		private void Fusion.IIntrusiveLinkedList.CopyTo(Array array, int index) { }

		public int get_Count() { }

		public bool get_IsEmpty() { }

		public PacketGroup* get_Tail() { }

		public bool IsInListSlow(PacketGroup* item) { }

		public PacketGroup* Next(PacketGroup* item) { }

		public PacketGroup* Prev(PacketGroup* item) { }

		public bool Remove(PacketGroup* item) { }

		public PacketGroup* RemoveFirst() { }

		public PacketGroup*[] ToArray() { }

		public bool TryPeekFirst(out PacketGroup* result) { }

		public bool TryRemoveFirst(out PacketGroup* result) { }

		private void ValidateNodeClear(PacketGroup* item) { }

		private void ValidateNodeSet(PacketGroup* item) { }

	}

	private static class TestIPs
	{
		public static readonly IPEndPoint TestNetIpv4; //Field offset: 0x0
		public static readonly IPEndPoint TestNetIpv6; //Field offset: 0x8

		private static TestIPs() { }

	}

	private static readonly ConcurrentDictionary<Guid, ConcurrentDictionary<int, NetAddress>> PendingRequests; //Field offset: 0x0

	private static StunClient() { }

	private static bool GetLocalAddress(ref AddressFamily addressFamily, out IPAddress localIP) { }

	internal static bool QueryLocalAddress(NetAddress boundLocalAddress, out AddressFamily addressFamily, out NetAddress localAddress) { }

	private static bool QueryPublicAddress(Func<byte[], NetAddress, bool> sendAnyData, AddressFamily originalFamily, ref Guid requestID, out bool skipNATDiscovery) { }

	[AsyncStateMachine(typeof(<QueryReflexiveInfo>d__3))]
	[DebuggerStepThrough]
	public static Task<StunResult> QueryReflexiveInfo(NetAddress boundLocalAddress, Func<byte[], NetAddress, bool> sendDataViaSocket, Nullable<NetAddress> customPublicAddress, string customStunServer = null, bool extendedAttempts = null, Func<bool> keepRunning = null) { }

	public static void Reset() { }

	public static bool TryParseAndStoreStunMessage(NetAddress* origin, byte* buffer, int bufferLength) { }

}

