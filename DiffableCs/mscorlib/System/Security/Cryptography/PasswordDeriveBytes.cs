namespace System.Security.Cryptography;

[ComVisible(True)]
public class PasswordDeriveBytes : DeriveBytes
{
	private int _extraCount; //Field offset: 0x10
	private int _prefix; //Field offset: 0x14
	private int _iterations; //Field offset: 0x18
	private byte[] _baseValue; //Field offset: 0x20
	private byte[] _extra; //Field offset: 0x28
	private byte[] _salt; //Field offset: 0x30
	private string _hashName; //Field offset: 0x38
	private byte[] _password; //Field offset: 0x40
	private HashAlgorithm _hash; //Field offset: 0x48

	public string HashName
	{
		 get { } //Length: 8
		 set { } //Length: 428
	}

	public int IterationCount
	{
		 get { } //Length: 8
		 set { } //Length: 280
	}

	public byte[] Salt
	{
		 get { } //Length: 116
		 set { } //Length: 356
	}

	public PasswordDeriveBytes(string strPassword, byte[] rgbSalt) { }

	public PasswordDeriveBytes(byte[] password, byte[] salt) { }

	public PasswordDeriveBytes(string strPassword, byte[] rgbSalt, string strHashName, int iterations) { }

	public PasswordDeriveBytes(byte[] password, byte[] salt, string hashName, int iterations) { }

	public PasswordDeriveBytes(string strPassword, byte[] rgbSalt, CspParameters cspParams) { }

	public PasswordDeriveBytes(byte[] password, byte[] salt, CspParameters cspParams) { }

	public PasswordDeriveBytes(string strPassword, byte[] rgbSalt, string strHashName, int iterations, CspParameters cspParams) { }

	public PasswordDeriveBytes(byte[] password, byte[] salt, string hashName, int iterations, CspParameters cspParams) { }

	private byte[] ComputeBaseValue() { }

	private byte[] ComputeBytes(int cb) { }

	public byte[] CryptDeriveKey(string algname, string alghashname, int keySize, byte[] rgbIV) { }

	protected override void Dispose(bool disposing) { }

	public string get_HashName() { }

	public int get_IterationCount() { }

	public byte[] get_Salt() { }

	[Obsolete("Rfc2898DeriveBytes replaces PasswordDeriveBytes for deriving key material from a password and is preferred in new applications.")]
	public override byte[] GetBytes(int cb) { }

	private void HashPrefix(CryptoStream cs) { }

	public override void Reset() { }

	public void set_HashName(string value) { }

	public void set_IterationCount(int value) { }

	public void set_Salt(byte[] value) { }

}

