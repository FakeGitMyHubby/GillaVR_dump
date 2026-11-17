namespace System.Security.Cryptography;

public class Rfc2898DeriveBytes : DeriveBytes
{
	private const int MinimumSaltSize = null; //Field offset: 0x0
	private readonly byte[] _password; //Field offset: 0x10
	private byte[] _salt; //Field offset: 0x18
	private uint _iterations; //Field offset: 0x20
	private HMAC _hmac; //Field offset: 0x28
	private int _blockSize; //Field offset: 0x30
	private byte[] _buffer; //Field offset: 0x38
	private uint _block; //Field offset: 0x40
	private int _startIndex; //Field offset: 0x44
	private int _endIndex; //Field offset: 0x48
	[CompilerGenerated]
	private readonly HashAlgorithmName <HashAlgorithm>k__BackingField; //Field offset: 0x50

	public HashAlgorithmName HashAlgorithm
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int IterationCount
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public byte[] Salt
	{
		 get { } //Length: 12
		 set { } //Length: 188
	}

	public Rfc2898DeriveBytes(byte[] password, byte[] salt, int iterations) { }

	public Rfc2898DeriveBytes(byte[] password, byte[] salt, int iterations, HashAlgorithmName hashAlgorithm) { }

	public Rfc2898DeriveBytes(string password, byte[] salt) { }

	public Rfc2898DeriveBytes(string password, byte[] salt, int iterations) { }

	public Rfc2898DeriveBytes(string password, byte[] salt, int iterations, HashAlgorithmName hashAlgorithm) { }

	public Rfc2898DeriveBytes(string password, int saltSize) { }

	public Rfc2898DeriveBytes(string password, int saltSize, int iterations) { }

	public Rfc2898DeriveBytes(string password, int saltSize, int iterations, HashAlgorithmName hashAlgorithm) { }

	public byte[] CryptDeriveKey(string algname, string alghashname, int keySize, byte[] rgbIV) { }

	protected override void Dispose(bool disposing) { }

	private byte[] Func() { }

	[CompilerGenerated]
	public HashAlgorithmName get_HashAlgorithm() { }

	public int get_IterationCount() { }

	public byte[] get_Salt() { }

	public override byte[] GetBytes(int cb) { }

	private void Initialize() { }

	private HMAC OpenHmac() { }

	public override void Reset() { }

	public void set_IterationCount(int value) { }

	public void set_Salt(byte[] value) { }

}

