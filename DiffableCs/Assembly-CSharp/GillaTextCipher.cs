//Type is in global namespace

public static class GillaTextCipher
{

	public static int Count(byte[] blob) { }

	public static byte[] Pack(IList<string> texts, byte[] key) { }

	private static int ReadInt(byte[] b, int at) { }

	public static string Unpack(byte[] blob, byte[] key, int index) { }

	private static void WriteInt(byte[] b, int at, int v) { }

	private static void Xor(byte[] data, byte[] key, int start, int count) { }

	private static void XorAt(byte[] data, byte[] key, int position) { }

}

