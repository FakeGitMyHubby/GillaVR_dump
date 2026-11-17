namespace Fusion.Sockets;

internal struct NetCommandConnect
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <TokenData>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public struct Offset
	{
		private int _offset; //Field offset: 0x0

		public Offset(NetBitBuffer* buffer) { }

		public int GetLength(NetBitBuffer* buffer) { }

	}

	public const int TOKEN_MAX_LENGTH_BYTES = null; //Field offset: 0x0
	public const int UNIQUE_ID_LENGTH_BYTES = null; //Field offset: 0x0
	public const int SIZE_BYTES = null; //Field offset: 0x0
	public const int SIZE_BITS = null; //Field offset: 0x0
	public NetCommandHeader Header; //Field offset: 0x0
	public int TokenLength; //Field offset: 0x4
	public NetConnectionId ConnectionId; //Field offset: 0x8
	[FixedBuffer(typeof(byte), 128)]
	public <TokenData>e__FixedBuffer TokenData; //Field offset: 0x10
	[FixedBuffer(typeof(byte), 8)]
	public <UniqueId>e__FixedBuffer UniqueId; //Field offset: 0x90

	public static int ClampTokenLength(int tokenLength) { }

	public static NetCommandConnect Create(NetConnectionId id, byte* token = null, int tokenLength = null, byte* uniqueId = null) { }

	public static byte[] GetTokenDataAsArray(NetCommandConnect command) { }

	public static byte[] GetUniqueIdAsArray(NetCommandConnect command) { }

}

