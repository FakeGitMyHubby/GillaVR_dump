namespace Fusion;

public static class CRC64
{
	private static readonly ulong[] _tab; //Field offset: 0x0

	private static CRC64() { }

	public static ulong Compute(byte* data, int length) { }

	public static ulong Compute(ReadOnlySpan<int> data) { }

	public static ulong Compute(ulong crc, byte* data, int offset, int length) { }

	public static ulong Compute(ulong crc, byte* data, int length) { }

}

