namespace Photon.Client.Encryption;

internal interface ICryptoProvider : NativeArray<GPUComponentHandle>
{

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public byte[] PublicKey
	{
		 get { } //Length: 0
	}

	public byte[] Decrypt(byte[] data) { }

	public byte[] Decrypt(byte[] data, int offset, int count) { }

	public void DeriveSharedKey(byte[] otherPartyPublicKey) { }

	public byte[] Encrypt(byte[] data) { }

	public byte[] Encrypt(byte[] data, int offset, int count) { }

	public bool get_IsInitialized() { }

	public byte[] get_PublicKey() { }

}

