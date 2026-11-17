namespace Fusion.Sockets;

public struct NetConnection
{
	internal struct StateConnectingData
	{
		public int Attempts; //Field offset: 0x0
		public double AttemptTimeout; //Field offset: 0x8

	}

	internal struct StateShutdownData
	{
		public double Timeout; //Field offset: 0x0
		public int Unmapped; //Field offset: 0x8

	}

	public enum WaveShape : int
	{
		Noise = null,
		Sine = null,
		Square = null,
		Triangle = null,
		Saw = null,
		ReverseSaw = null,
	}

	internal const byte UNIQUE_ID_SIZE = null; //Field offset: 0x0
	internal ulong MapHash; //Field offset: 0x0
	internal NetConnection* MapNext; //Field offset: 0x8
	internal EntryState MapState; //Field offset: 0x10
	internal NetConnectionId LocalId; //Field offset: 0x18
	internal NetConnectionId RemoteId; //Field offset: 0x20
	internal NetAddress Address; //Field offset: 0x28
	internal NetConnectionStatus Status; //Field offset: 0x40
	internal double Rtt; //Field offset: 0x48
	internal double SendTime; //Field offset: 0x50
	internal double RecvTime; //Field offset: 0x58
	internal StateConnectingData StateConnecting; //Field offset: 0x60
	internal StateDisconnectedData StateDisconnected; //Field offset: 0x70
	internal StateShutdownData StateShutdown; //Field offset: 0x80
	internal byte* ConnectionToken; //Field offset: 0x90
	internal int ConnectionTokenLength; //Field offset: 0x98
	internal byte* DisconnectToken; //Field offset: 0xA0
	internal int DisconnectTokenLength; //Field offset: 0xA8
	internal long UniqueIdHash; //Field offset: 0xB0
	internal byte* UniqueId; //Field offset: 0xB8
	internal uint Counter; //Field offset: 0xC0
	internal Connection* V2; //Field offset: 0xC8

	public bool Active
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public NetConnectionStatus ConnectionStatus
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public NetConnectionId LocalConnectionId
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public NetAddress RemoteAddress
	{
		[IsReadOnly]
		 get { } //Length: 20
	}

	public NetConnectionId RemoteConnectionId
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public double RoundTripTime
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	[IsReadOnly]
	public bool get_Active() { }

	[IsReadOnly]
	public NetConnectionStatus get_ConnectionStatus() { }

	[IsReadOnly]
	public NetConnectionId get_LocalConnectionId() { }

	[IsReadOnly]
	public NetAddress get_RemoteAddress() { }

	[IsReadOnly]
	public NetConnectionId get_RemoteConnectionId() { }

	[IsReadOnly]
	public double get_RoundTripTime() { }

	internal static void Initialize(NetConnection* c, short group, short index, NetConfig* config) { }

	internal static void Reset(NetConnection* c) { }

	internal static void SetRtt(NetConnection* c, double rtt = null) { }

	[IsReadOnly]
	public override string ToString() { }

}

