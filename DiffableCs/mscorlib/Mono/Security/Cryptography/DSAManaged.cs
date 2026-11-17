namespace Mono.Security.Cryptography;

internal class DSAManaged : DSA
{
	public delegate KeyGeneratedEventHandler
	{

		public KeyGeneratedEventHandler(object object, nint method) { }

		public virtual void Invoke(object sender, EventArgs e) { }

	}

	private bool keypairGenerated; //Field offset: 0x20
	private bool m_disposed; //Field offset: 0x21
	private BigInteger p; //Field offset: 0x28
	private BigInteger q; //Field offset: 0x30
	private BigInteger g; //Field offset: 0x38
	private BigInteger x; //Field offset: 0x40
	private BigInteger y; //Field offset: 0x48
	private BigInteger j; //Field offset: 0x50
	private BigInteger seed; //Field offset: 0x58
	private int counter; //Field offset: 0x60
	private bool j_missing; //Field offset: 0x64
	private RandomNumberGenerator rng; //Field offset: 0x68
	[CompilerGenerated]
	private KeyGeneratedEventHandler KeyGenerated; //Field offset: 0x70

	public event KeyGeneratedEventHandler KeyGenerated
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override string KeyExchangeAlgorithm
	{
		 get { } //Length: 8
	}

	public override int KeySize
	{
		 get { } //Length: 36
	}

	public bool PublicOnly
	{
		 get { } //Length: 116
	}

	private RandomNumberGenerator Random
	{
		 get { } //Length: 48
	}

	public override string SignatureAlgorithm
	{
		 get { } //Length: 64
	}

	public DSAManaged(int dwKeySize) { }

	private void add(byte[] a, byte[] b, int value) { }

	[CompilerGenerated]
	public void add_KeyGenerated(KeyGeneratedEventHandler value) { }

	public override byte[] CreateSignature(byte[] rgbHash) { }

	protected override void Dispose(bool disposing) { }

	public override DSAParameters ExportParameters(bool includePrivateParameters) { }

	protected override void Finalize() { }

	private void Generate() { }

	private void GenerateKeyPair() { }

	private void GenerateParams(int keyLength) { }

	public override string get_KeyExchangeAlgorithm() { }

	public override int get_KeySize() { }

	public bool get_PublicOnly() { }

	private RandomNumberGenerator get_Random() { }

	public override string get_SignatureAlgorithm() { }

	public override void ImportParameters(DSAParameters parameters) { }

	private byte[] NormalizeArray(byte[] array) { }

	[CompilerGenerated]
	public void remove_KeyGenerated(KeyGeneratedEventHandler value) { }

	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature) { }

}

