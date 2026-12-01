namespace Fusion.Sockets;

public struct ReliableKey : T
{
	public struct Entry
	{
		public Entry* Next; //Field offset: 0x0
		public ulong Hash; //Field offset: 0x8
		public EntryState State; //Field offset: 0x10
		public NetAddress Address; //Field offset: 0x18
		public short Group; //Field offset: 0x30

	}

	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_DATA = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_DATA = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public <Data>e__FixedBuffer Data; //Field offset: 0x0

	public bool Equals(ReliableKey other) { }

	public override bool Equals(object obj) { }

	public static ReliableKey FromInts(int key0 = null, int key1 = null, int key2 = null, int key3 = null) { }

	public static ReliableKey FromULongs(ulong key0 = null, ulong key1 = null) { }

	public override int GetHashCode() { }

	public void GetInts(out int key0, out int key1, out int key2, out int key3) { }

	public void GetUlongs(out ulong key0, out ulong key1) { }

	public static bool op_Equality(ReliableKey a, ReliableKey b) { }

	public static bool op_Inequality(ReliableKey a, ReliableKey b) { }

}

