namespace Fusion.Sockets.V2;

[GenerateIntrusiveLinkedList("_node", FreeMethod = "Free")]
internal struct PacketGroup
{
	private class DebuggerProxy
	{
		[DebuggerBrowsable(3)]
		public readonly PacketGroup*[] Items; //Field offset: 0x10

		public DebuggerProxy(List list) { }

	}

	public struct StateType
	{
		[NativeInteger]
		public nuint UserToken; //Field offset: 0x0
		public bool WasLost; //Field offset: 0x8
		public bool WasDelivered; //Field offset: 0x9
		public uint FragmentGroup; //Field offset: 0xC
		public int FragmentCount; //Field offset: 0x10
		public ulong* FragmentsDelivered; //Field offset: 0x18
		public int FragmentsDeliveredCount; //Field offset: 0x20

		[IsReadOnly]
		public override string ToString() { }

	}

	private PacketGroup* _next; //Field offset: 0x0
	private PacketGroup* _prev; //Field offset: 0x8
	public StateType State; //Field offset: 0x10

	public static PacketGroup* Alloc() { }

	public static void Free(ref PacketGroup* group) { }

	public bool IsDelivered(uint fragment) { }

	public bool SetDelivered(uint fragment) { }

}

