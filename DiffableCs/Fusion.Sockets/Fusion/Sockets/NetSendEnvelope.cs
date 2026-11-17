namespace Fusion.Sockets;

internal struct NetSendEnvelope
{
	public UniquePtr UserData; //Field offset: 0x0
	public readonly double SendTime; //Field offset: 0x10
	public readonly ushort Sequence; //Field offset: 0x18
	internal readonly NetPacketType PacketType; //Field offset: 0x1A

	public NetSendEnvelope(double sendTime, ushort sequence, NetPacketType packetType, ref UniquePtr userData) { }

}

