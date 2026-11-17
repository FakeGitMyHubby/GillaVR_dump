namespace System.Numerics;

[Il2CppEagerStaticClassConstruction]
internal static class BitOperations
{
	private const uint DebruijnSeq32 = null; //Field offset: 0x0
	private const ulong DebruijnSeq64 = null; //Field offset: 0x0

	private static ReadOnlySpan<byte> DebruijnTable32
	{
		 get { } //Length: 80
	}

	private static ReadOnlySpan<byte> DebruijnTable64
	{
		 get { } //Length: 80
	}

	private static int BitScanForward(uint v) { }

	private static int BitScanForward(ulong v) { }

	private static int BitScanReverse(uint v) { }

	private static int BitScanReverse(ulong v) { }

	private static ReadOnlySpan<byte> get_DebruijnTable32() { }

	private static ReadOnlySpan<byte> get_DebruijnTable64() { }

	public static bool IsPow2(uint value) { }

	public static bool IsPow2(ulong value) { }

	public static bool IsPow2(nuint value) { }

	public static int LeadingZeroCount(uint value) { }

	public static int LeadingZeroCount(ulong value) { }

	public static int Log2(uint value) { }

	public static int Log2(ulong value) { }

	public static int Log2(nuint value) { }

	public static int PopCount(nuint value) { }

	public static int PopCount(ulong value) { }

	public static int PopCount(uint value) { }

	public static uint RotateLeft(uint value, int offset) { }

	public static ulong RotateLeft(ulong value, int offset) { }

	public static nuint RotateLeft(nuint value, int offset) { }

	public static uint RotateRight(uint value, int offset) { }

	public static ulong RotateRight(ulong value, int offset) { }

	public static nuint RotateRight(nuint value, int offset) { }

	public static uint RoundUpToPowerOf2(uint value) { }

	public static ulong RoundUpToPowerOf2(ulong value) { }

	public static nuint RoundUpToPowerOf2(nuint value) { }

	public static int TrailingZeroCount(int value) { }

	public static int TrailingZeroCount(long value) { }

	public static int TrailingZeroCount(nint value) { }

	public static int TrailingZeroCount(uint value) { }

	public static int TrailingZeroCount(ulong value) { }

	public static int TrailingZeroCount(nuint value) { }

}

