namespace Fusion;

[Extension]
internal static class BitOperationsExtensions
{

	[Extension]
	public static bool FindHighestOne(int value, out int index) { }

	[Extension]
	public static bool FindHighestOne(long value, out int index) { }

	[Extension]
	public static bool FindHighestOne(nint value, out int index) { }

	[Extension]
	public static bool FindHighestOne(uint value, out int index) { }

	[Extension]
	public static bool FindHighestOne(ulong value, out int index) { }

	[Extension]
	public static bool FindHighestOne(nuint value, out int index) { }

	[Extension]
	public static bool FindLowestOne(int value, out int index) { }

	[Extension]
	public static bool FindLowestOne(long value, out int index) { }

	[Extension]
	public static bool FindLowestOne(nint value, out int index) { }

	[Extension]
	public static bool FindLowestOne(uint value, out int index) { }

	[Extension]
	public static bool FindLowestOne(ulong value, out int index) { }

	[Extension]
	public static bool FindLowestOne(nuint value, out int index) { }

	[Extension]
	public static nuint IsolateHighestOne(nuint value) { }

	[Extension]
	public static ulong IsolateHighestOne(ulong value) { }

	[Extension]
	public static uint IsolateHighestOne(uint value) { }

	[Extension]
	public static byte IsolateHighestOne(byte value) { }

	[Extension]
	public static ushort IsolateHighestOne(ushort value) { }

	[Extension]
	public static long IsolateHighestOne(long value) { }

	[Extension]
	public static int IsolateHighestOne(int value) { }

	[Extension]
	public static short IsolateHighestOne(short value) { }

	[Extension]
	public static sbyte IsolateHighestOne(sbyte value) { }

	[Extension]
	public static nint IsolateHighestOne(nint value) { }

	[Extension]
	public static nuint IsolateLowestOne(nuint value) { }

	[Extension]
	public static ulong IsolateLowestOne(ulong value) { }

	[Extension]
	public static uint IsolateLowestOne(uint value) { }

	[Extension]
	public static ushort IsolateLowestOne(ushort value) { }

	[Extension]
	public static byte IsolateLowestOne(byte value) { }

	[Extension]
	public static long IsolateLowestOne(long value) { }

	[Extension]
	public static int IsolateLowestOne(int value) { }

	[Extension]
	public static short IsolateLowestOne(short value) { }

	[Extension]
	public static sbyte IsolateLowestOne(sbyte value) { }

	[Extension]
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

