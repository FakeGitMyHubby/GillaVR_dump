namespace Fusion;

[Extension]
public static class BinUtils
{
	private static readonly string[] _byteHexValue; //Field offset: 0x0

	private static BinUtils() { }

	public static string BytesToHex(byte* buffer, int length, int columns = null, string rowSeparator = null, string columnSeparator = null) { }

	public static string BytesToHex(byte[] buffer, int columns = null) { }

	public static string BytesToHex(ReadOnlySpan<byte> buffer, int columns = null) { }

	public static string ByteToHex(byte value) { }

	public static int HexToBytes(string str, byte* buffer, int length) { }

	public static ValueTuple<int, int> HexToInts(string str, int* buffer, int length) { }

	[Extension]
	public static T Read(Span<byte> source) { }

	[Extension]
	public static T Read(Span<int> source) { }

	[Extension]
	internal static void RepeatingCopyTo(ReadOnlySpan<byte> src, Span<byte> dst) { }

	private static bool TryHexToByte(char c, out byte result) { }

	public static string WordsToHex(int* buffer, int length, int columns = null, string rowSeparator = null, string columnSeparator = null) { }

	public static string WordsToHex(uint* buffer, int length, int columns = null, string rowSeparator = null, string columnSeparator = null) { }

	public static string WordsToHex(ReadOnlySpan<int> buffer, int columns = null, string rowSeparator = null, string columnSeparator = null) { }

	public static string WordsToHex(ReadOnlySpan<uint> buffer, int columns = null, string rowSeparator = null, string columnSeparator = null) { }

}

