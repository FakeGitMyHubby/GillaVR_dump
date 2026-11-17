namespace Fusion.Sockets;

internal struct NetUnreliableHeader
{
	public const int SIZE_IN_BITS = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_PACKET_TYPE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_PACKET_TYPE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public NetPacketType PacketType; //Field offset: 0x0

	public static NetUnreliableHeader Create() { }

}

