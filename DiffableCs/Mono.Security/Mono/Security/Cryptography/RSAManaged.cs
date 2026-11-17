namespace Mono.Security.Cryptography;

public class RSAManaged : RSA
{
	public class EncryptedPrivateKeyInfo
	{
		private string _algorithm; //Field offset: 0x10
		private byte[] _salt; //Field offset: 0x18
		private int _iterations; //Field offset: 0x20
		private byte[] _data; //Field offset: 0x28

		public string Algorithm
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public byte[] EncryptedData
		{
			 get { } //Length: 116
			 set { } //Length: 144
		}

		public int IterationCount
		{
			 get { } //Length: 8
			 set { } //Length: 112
		}

		public byte[] Salt
		{
			 get { } //Length: 192
		}

		public EncryptedPrivateKeyInfo() { }

		public EncryptedPrivateKeyInfo(byte[] data) { }

		private void Decode(byte[] data) { }

		public string get_Algorithm() { }

		public byte[] get_EncryptedData() { }

		public int get_IterationCount() { }

		public byte[] get_Salt() { }

		public byte[] GetBytes() { }

		public void set_Algorithm(string value) { }

		public void set_EncryptedData(byte[] value) { }

		public void set_IterationCount(int value) { }

	}

	private bool isCRTpossible; //Field offset: 0x20
	private bool keyBlinding; //Field offset: 0x21
	private bool keypairGenerated; //Field offset: 0x22
	private bool m_disposed; //Field offset: 0x23
	private BigInteger d; //Field offset: 0x28
	private BigInteger p; //Field offset: 0x30
	private BigInteger q; //Field offset: 0x38
	private BigInteger dp; //Field offset: 0x40
	private BigInteger dq; //Field offset: 0x48
	private BigInteger qInv; //Field offset: 0x50
	private BigInteger n; //Field offset: 0x58
	private BigInteger e; //Field offset: 0x60
	[CompilerGenerated]
	private KeyGeneratedEventHandler KeyGenerated; //Field offset: 0x68

	public override string KeyExchangeAlgorithm
	{
		 get { } //Length: 64
	}

	public override int KeySize
	{
		 get { } //Length: 160
	}

	public bool PublicOnly
	{
		 get { } //Length: 168
	}

	public override string SignatureAlgorithm
	{
		 get { } //Length: 64
	}

	public RSAManaged() { }

	public RSAManaged(int keySize) { }

	public override byte[] DecryptValue(byte[] rgb) { }

	protected override void Dispose(bool disposing) { }

	public override byte[] EncryptValue(byte[] rgb) { }

	public override RSAParameters ExportParameters(bool includePrivateParameters) { }

	protected override void Finalize() { }

	private void GenerateKeyPair() { }

	public override string get_KeyExchangeAlgorithm() { }

	public override int get_KeySize() { }

	public bool get_PublicOnly() { }

	public override string get_SignatureAlgorithm() { }

	private byte[] GetPaddedValue(BigInteger value, int length) { }

	public override void ImportParameters(RSAParameters parameters) { }

	public override string ToXmlString(bool includePrivateParameters) { }

}

