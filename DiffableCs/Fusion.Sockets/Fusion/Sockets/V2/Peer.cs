namespace Fusion.Sockets.V2;

internal struct Peer
{
	public Timer Timer; //Field offset: 0x0
	public NetSocket Socket; //Field offset: 0x18
	public Pool SendPool; //Field offset: 0x20
	public Pool RecvPool; //Field offset: 0x21
	public int GameSendCount; //Field offset: 0x24
	public int GameReliableSendCount; //Field offset: 0x28

	public double Clock
	{
		[IsReadOnly]
		 get { } //Length: 196
	}

	public static Peer* Alloc() { }

	public static void Free(Peer* peer) { }

	[IsReadOnly]
	public double get_Clock() { }

	public static void Send(INetSocket socket, Peer* peer, Packet* packet) { }

}

