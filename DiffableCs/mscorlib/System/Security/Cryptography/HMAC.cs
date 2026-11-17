namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class HMAC : KeyedHashAlgorithm
{
	private int blockSizeValue; //Field offset: 0x30
	internal string m_hashName; //Field offset: 0x38
	internal HashAlgorithm m_hash1; //Field offset: 0x40
	internal HashAlgorithm m_hash2; //Field offset: 0x48
	private byte[] m_inner; //Field offset: 0x50
	private byte[] m_outer; //Field offset: 0x58
	private bool m_hashing; //Field offset: 0x60

	protected int BlockSizeValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string HashName
	{
		 get { } //Length: 8
		 set { } //Length: 168
	}

	public override byte[] Key
	{
		 get { } //Length: 120
		 set { } //Length: 96
	}

	protected HMAC() { }

	public static HMAC Create() { }

	public static HMAC Create(string algorithmName) { }

	protected override void Dispose(bool disposing) { }

	protected int get_BlockSizeValue() { }

	public string get_HashName() { }

	public override byte[] get_Key() { }

	internal static HashAlgorithm GetHashAlgorithmWithFipsFallback(Func<HashAlgorithm> createStandardHashAlgorithmCallback, Func<HashAlgorithm> createFipsHashAlgorithmCallback) { }

	protected override void HashCore(byte[] rgb, int ib, int cb) { }

	protected override byte[] HashFinal() { }

	public override void Initialize() { }

	internal void InitializeKey(byte[] key) { }

	protected void set_BlockSizeValue(int value) { }

	public void set_HashName(string value) { }

	public override void set_Key(byte[] value) { }

	private void UpdateIOPadBuffers() { }

}

