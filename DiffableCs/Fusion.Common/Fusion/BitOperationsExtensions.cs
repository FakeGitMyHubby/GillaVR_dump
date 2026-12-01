namespace Fusion;

internal static class BitOperationsExtensions
{

	public static bool FindHighestOne(int value, out int index) { }

	public static bool FindHighestOne(long value, out int index) { }

	public static bool FindHighestOne(nint value, out int index) { }

	public static bool FindHighestOne(uint value, out int index) { }

	public static bool FindHighestOne(ulong value, out int index) { }

	public static bool FindHighestOne(nuint value, out int index) { }

	public static bool FindLowestOne(int value, out int index) { }

	public static bool FindLowestOne(long value, out int index) { }

	public static bool FindLowestOne(nint value, out int index) { }

	public static bool FindLowestOne(uint value, out int index) { }

	public static bool FindLowestOne(ulong value, out int index) { }

	public static bool FindLowestOne(nuint value, out int index) { }

	public static nuint IsolateHighestOne(nuint value) { }

	public static ulong IsolateHighestOne(ulong value) { }

	public static uint IsolateHighestOne(uint value) { }

	public static byte IsolateHighestOne(byte value) { }

	public static ushort IsolateHighestOne(ushort value) { }

	public static long IsolateHighestOne(long value) { }

	public static int IsolateHighestOne(int value) { }

	public static short IsolateHighestOne(short value) { }

	public static sbyte IsolateHighestOne(sbyte value) { }

	public static nint IsolateHighestOne(nint value) { }

	public static nuint IsolateLowestOne(nuint value) { }

	public static ulong IsolateLowestOne(ulong value) { }

	public static uint IsolateLowestOne(uint value) { }

	public static ushort IsolateLowestOne(ushort value) { }

	public static byte IsolateLowestOne(byte value) { }

	public static long IsolateLowestOne(long value) { }

	public static int IsolateLowestOne(int value) { }

	public static short IsolateLowestOne(short value) { }

	public static sbyte IsolateLowestOne(sbyte value) { }

	public static nint IsolateLowestOne(nint value) { }

	public static bool IsPow2(int value) { }

	public static bool IsPow2(long value) { }

	public static bool IsPow2(nint value) { }

	public static int LeadingZeroCount(byte value) { }

	public static int LeadingZeroCount(ushort value) { }

	public static int LeadingZeroCount(nint value) { }

	public static int LeadingZeroCount(short value) { }

	public static int LeadingZeroCount(int value) { }

	public static int LeadingZeroCount(long value) { }

	public static int LeadingZeroCount(sbyte value) { }

	public static bool Log2(int value, out int result) { }

	public static bool Log2(long value, out int result) { }

	public static bool Log2(nint value, out int result) { }

	public static int PopCount(int value) { }

	public static int PopCount(long value) { }

	public static int PopCount(nint value) { }

	public static ushort RotateLeft(ushort value, int offset) { }

	public static byte RotateLeft(byte value, int offset) { }

	public static nint RotateLeft(nint value, int offset) { }

	public static sbyte RotateLeft(sbyte value, int offset) { }

	public static int RotateLeft(int value, int offset) { }

	public static short RotateLeft(short value, int offset) { }

	public static long RotateLeft(long value, int offset) { }

	public static byte RotateRight(byte value, int offset) { }

	public static ushort RotateRight(ushort value, int offset) { }

	public static nint RotateRight(nint value, int offset) { }

	public static sbyte RotateRight(sbyte value, int offset) { }

	public static int RotateRight(int value, int offset) { }

	public static short RotateRight(short value, int offset) { }

	public static long RotateRight(long value, int offset) { }

	public static uint RoundUpToPowerOf2Checked(uint value) { }

	public static ulong RoundUpToPowerOf2Checked(ulong value) { }

	public static nuint RoundUpToPowerOf2Checked(nuint value) { }

	private static void ThrowRoundUpToPowerOf2Overflow(ulong value) { }

	public static int TrailingZeroCount(sbyte value) { }

	public static int TrailingZeroCount(short value) { }

	public static int TrailingZeroCount(byte value) { }

	public static int TrailingZeroCount(ushort value) { }

	public static bool TryRoundUpToPowerOf2(nuint value, out nuint result) { }

	public static bool TryRoundUpToPowerOf2(uint value, out uint result) { }

	public static bool TryRoundUpToPowerOf2(ulong value, out ulong result) { }

}

