namespace Fusion.Sockets;

public struct NetConnectionId : T
{
	internal struct StateDisconnectedData
	{
		public NetDisconnectReason Reason; //Field offset: 0x0
		public int CallbackInvoked; //Field offset: 0x4
		public int SentDisconnectCommand; //Field offset: 0x8

	}

	internal ulong Raw; //Field offset: 0x0
	public short Group; //Field offset: 0x0
	public short GroupIndex; //Field offset: 0x2
	internal uint Generation; //Field offset: 0x4

	public bool Equals(NetConnectionId other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetConnectionId a, NetConnectionId b) { }

	public static bool op_Inequality(NetConnectionId a, NetConnectionId b) { }

	public override string ToString() { }

}

