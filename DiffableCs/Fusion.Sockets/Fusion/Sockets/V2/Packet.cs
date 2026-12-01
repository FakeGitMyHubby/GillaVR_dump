namespace Fusion.Sockets.V2;

internal struct Packet
{
	private class DebuggerProxy
	{
		public readonly Packet*[] Items; //Field offset: 0x10

		public DebuggerProxy(List list) { }

	}

	public struct Pool
	{

		public static void FreeAll(Pool* pool) { }

		public static Packet* Get(Pool* pool) { }

		public static void Return(Pool* pool, ref Packet* packet) { }

	}

	public struct StateType
	{
		public double SendTime; //Field offset: 0x0
		public NetAddress Address; //Field offset: 0x8
		public int Size; //Field offset: 0x20
		public byte* Buffer; //Field offset: 0x28
		public Pool* Pool; //Field offset: 0x30
		public PacketGroup* Group; //Field offset: 0x38

		public override string ToString() { }

	}

	private Packet* _next; //Field offset: 0x0
	private Packet* _prev; //Field offset: 0x8
	public StateType State; //Field offset: 0x10

	public Header* Header
	{
		 get { } //Length: 8
	}

	public static Packet* Alloc() { }

	public static void Free(ref Packet* packet) { }

	public Header* get_Header() { }

	public static void Release(ref Packet* packet, string callerMember = null, int lineNumber = null) { }

	public override string ToString() { }

}

