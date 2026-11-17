namespace Internal.Cryptography;

[Extension]
internal static class Helpers
{

	[Extension]
	public static byte[] CloneByteArray(byte[] src) { }

	public static byte[] GenerateRandom(int count) { }

	private static char NibbleToHex(byte b) { }

	[Extension]
	public static char[] ToHexArrayUpper(byte[] bytes) { }

	[Extension]
	public static string ToHexStringUpper(byte[] bytes) { }

	public static void WriteInt(uint i, byte[] arr, int offset) { }

}

