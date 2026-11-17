namespace Mono.Security.Cryptography;

public sealed class CryptoConvert
{

	public static RSA FromCapiPrivateKeyBlob(byte[] blob) { }

	public static RSA FromCapiPrivateKeyBlob(byte[] blob, int offset) { }

	public static byte[] FromHex(string hex) { }

	private static byte FromHexChar(char c) { }

	private static RSAParameters GetParametersFromCapiPrivateKeyBlob(byte[] blob, int offset) { }

	public static string ToHex(byte[] input) { }

	private static int ToInt32LE(byte[] bytes, int offset) { }

	private static uint ToUInt32LE(byte[] bytes, int offset) { }

	private static byte[] Trim(byte[] array) { }

}

