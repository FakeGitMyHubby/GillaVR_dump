namespace Fusion.Sockets;

internal struct NetCommandRejoin
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <TokenData>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public const int SIZE_BYTES = null; //Field offset: 0x0
	public const int SIZE_BITS = null; //Field offset: 0x0
	public const int SESSION_MAX_LENGTH_BYTES = null; //Field offset: 0x0
	public const int SESSION_MAX_LENGTH_CHARS = null; //Field offset: 0x0
	public NetCommandHeader Header; //Field offset: 0x0
	public int SessionIDLength; //Field offset: 0x2
	[FixedBuffer(typeof(byte), 512)]
	public <SessionName>e__FixedBuffer SessionName; //Field offset: 0x6

	private static int ClampLength(int tokenLength) { }

	public static NetCommandRejoin Create(string sessionID) { }

	public static string GetSessionId(NetCommandRejoin command) { }

}

