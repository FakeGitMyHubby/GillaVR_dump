namespace Mono.Security.Cryptography;

internal class RSAManaged : RSA
{
	private enum ExtenderType : int
	{
		None = null,
		Simple = null,
		Voiced = null,
		Conditional = null,
		Buggy = null,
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

	public event KeyGeneratedEventHandler KeyGenerated
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public bool IsCrtPossible
	{
		 get { } //Length: 32
	}

	public override string KeyExchangeAlgorithm
	{
		 get { } //Length: 64
	}

	public override int KeySize
	{
		 get { } //Length: 156
	}

	public bool PublicOnly
	{
		 get { } //Length: 160
	}

	public override string SignatureAlgorithm
	{
		 get { } //Length: 64
	}

	public RSAManaged(int keySize) { }

	[CompilerGenerated]
	public void add_KeyGenerated(KeyGeneratedEventHandler value) { }

	public override byte[] DecryptValue(byte[] rgb) { }

	protected override void Dispose(bool disposing) { }

	public override byte[] EncryptValue(byte[] rgb) { }

	public override RSAParameters ExportParameters(bool includePrivateParameters) { }

	protected override void Finalize() { }

	private void GenerateKeyPair() { }

	public bool get_IsCrtPossible() { }

	public override string get_KeyExchangeAlgorithm() { }

	public override int get_KeySize() { }

	public bool get_PublicOnly() { }

	public override string get_SignatureAlgorithm() { }

	private byte[] GetPaddedValue(BigInteger value, int length) { }

	public override void ImportParameters(RSAParameters parameters) { }

	[CompilerGenerated]
	public void remove_KeyGenerated(KeyGeneratedEventHandler value) { }

	public override string ToXmlString(bool includePrivateParameters) { }

}

