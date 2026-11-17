namespace Mono.Security.Cryptography;

public sealed class PKCS8
{
	public class Initial : AttributeTypeAndValue
	{

		public Initial() { }

	}

	public class PrivateKeyInfo
	{
		private int _version; //Field offset: 0x10
		private string _algorithm; //Field offset: 0x18
		private byte[] _key; //Field offset: 0x20
		private ArrayList _list; //Field offset: 0x28

		public string Algorithm
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public byte[] PrivateKey
		{
			 get { } //Length: 116
			 set { } //Length: 244
		}

		public PrivateKeyInfo() { }

		public PrivateKeyInfo(byte[] data) { }

		private void Decode(byte[] data) { }

		public static DSA DecodeDSA(byte[] privateKey, DSAParameters dsaParameters) { }

		public static RSA DecodeRSA(byte[] keypair) { }

		public static byte[] Encode(RSA rsa) { }

		public static byte[] Encode(DSA dsa) { }

		public static byte[] Encode(AsymmetricAlgorithm aa) { }

		public string get_Algorithm() { }

		public byte[] get_PrivateKey() { }

		public byte[] GetBytes() { }

		private static byte[] Normalize(byte[] bigInt, int length) { }

		private static byte[] RemoveLeadingZero(byte[] bigInt) { }

		public void set_Algorithm(string value) { }

		public void set_PrivateKey(byte[] value) { }

	}


}

