namespace Fusion.Sockets.V2;

internal struct Header
{
	internal const int BYTE_OF_CHANNEL = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__RESERVED_0 = null; //Field offset: 0x0
	internal const int BYTE_OF_SEQUENCE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_SEQUENCE = null; //Field offset: 0x0
	internal const int BYTE_OF_ACK_SEQUENCE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_ACK_SEQUENCE = null; //Field offset: 0x0
	internal const int BYTE_OF_ACK_MASK = null; //Field offset: 0x0
	internal const int BYTE_OF__RESERVED_0 = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_ACK_MASK = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_FRAG_GROUP = null; //Field offset: 0x0
	internal const int BYTE_OF_FRAG_INDEX = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_FRAG_INDEX = null; //Field offset: 0x0
	internal const int BYTE_OF_FRAG_COUNT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_FRAG_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF__RESERVED_1 = null; //Field offset: 0x0
	internal const int BYTE_OF_FRAG_GROUP = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_CHANNEL = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_PACKET_TYPE_V2 = null; //Field offset: 0x0
	internal const int BYTE_OF_PACKET_TYPE_V2 = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_PACKET_TYPE = null; //Field offset: 0x0
	internal const int BYTE_OF_PACKET_TYPE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__RESERVED_1 = null; //Field offset: 0x0
	public NetPacketType PacketType; //Field offset: 0x0
	public PacketTypeV2 PacketTypeV2; //Field offset: 0x1
	public byte Channel; //Field offset: 0x2
	private byte _reserved_0; //Field offset: 0x3
	public ushort Sequence; //Field offset: 0x4
	public ushort AckSequence; //Field offset: 0x6
	public ulong AckMask; //Field offset: 0x8
	public uint FragGroup; //Field offset: 0x10
	public uint FragIndex; //Field offset: 0x14
	public uint FragCount; //Field offset: 0x18
	private uint _reserved_1; //Field offset: 0x1C

	public bool IsLastFrag
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	[IsReadOnly]
	public bool get_IsLastFrag() { }

	public bool Is(PacketTypeV2 type) { }

	[IsReadOnly]
	public override string ToString() { }

}

