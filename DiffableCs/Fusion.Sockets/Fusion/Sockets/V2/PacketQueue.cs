namespace Fusion.Sockets.V2;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct PacketQueue : IEnumerable<ApplicationInvite>
{
	private readonly Connection* connection; //Field offset: 0x0
	private readonly Channel* channel; //Field offset: 0x8
	private readonly PacketGroup* group; //Field offset: 0x10
	private Packet* first; //Field offset: 0x18
	private Packet* current; //Field offset: 0x20
	private readonly bool progress; //Field offset: 0x28

	public PacketQueue(Connection* connection, Channel* channel, nuint userToken, bool progress) { }

	public void Add(ReadOnlySpan<byte> data) { }

	public void Dispose() { }

	private Packet* NextPacket() { }

}

