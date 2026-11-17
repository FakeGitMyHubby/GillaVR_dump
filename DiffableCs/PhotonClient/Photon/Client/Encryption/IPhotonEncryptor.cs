namespace Photon.Client.Encryption;

public interface IPhotonEncryptor
{

	public int LogLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int CalculateEncryptedSize(int unencryptedSize) { }

	public int CalculateFragmentLength() { }

	public byte[] Decrypt2(byte[] data, int offset, int len, byte[] header, out int outLen) { }

	public void Encrypt2(byte[] data, int len, byte[] header, byte[] output, int outOffset, ref int outSize) { }

	public int get_LogLevel() { }

	public void Init(byte[] encryptionSecret, byte[] hmacSecret, byte[] ivBytes = null, bool chainingModeGCM = null, int mtu = null) { }

	public void set_LogLevel(int value) { }

}

