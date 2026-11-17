namespace System.Security.Cryptography;

[ComVisible(True)]
public class HMACSHA512 : HMAC
{
	private bool m_useLegacyBlockSize; //Field offset: 0x61

	private int BlockSize
	{
		 get { } //Length: 24
	}

	public bool ProduceLegacyHmacValues
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public HMACSHA512() { }

	public HMACSHA512(byte[] key) { }

	private int get_BlockSize() { }

	public bool get_ProduceLegacyHmacValues() { }

	public void set_ProduceLegacyHmacValues(bool value) { }

}

