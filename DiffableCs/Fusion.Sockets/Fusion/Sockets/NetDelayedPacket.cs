namespace Fusion.Sockets;

[GenerateIntrusiveLinkedList("_node", FreeMethod = "FusionUnsafe.Free")]
internal struct NetDelayedPacket
{
	private class DebuggerProxy
	{
		[DebuggerBrowsable(3)]
		public readonly NetDelayedPacket*[] Items; //Field offset: 0x10

		public DebuggerProxy(List list) { }

	}

	private NetDelayedPacket* _next; //Field offset: 0x0
	private NetDelayedPacket* _prev; //Field offset: 0x8
	public double DeliveryTime; //Field offset: 0x10
	public NetAddress Address; //Field offset: 0x18
	public byte* Data; //Field offset: 0x30
	public int DataLength; //Field offset: 0x38

	public static NetDelayedPacket* Create(int dataLength) { }

	public static void Dispose(ref NetDelayedPacket* delayed) { }

}

