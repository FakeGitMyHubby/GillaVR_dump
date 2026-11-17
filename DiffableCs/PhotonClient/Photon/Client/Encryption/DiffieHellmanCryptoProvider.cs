namespace Photon.Client.Encryption;

internal class DiffieHellmanCryptoProvider : T, IEnumerable<KeyValue<TKey, TValue>>
{
	private static readonly BigInteger primeRoot; //Field offset: 0x0
	private readonly BigInteger prime; //Field offset: 0x10
	private readonly BigInteger secret; //Field offset: 0x20
	private readonly BigInteger publicKey; //Field offset: 0x30
	private Rijndael crypto; //Field offset: 0x40
	private byte[] sharedKey; //Field offset: 0x48

	public bool IsInitialized
	{
		 get { } //Length: 16
	}

	public byte[] PublicKey
	{
		 get { } //Length: 116
	}

	private static DiffieHellmanCryptoProvider() { }

	public DiffieHellmanCryptoProvider() { }

	public DiffieHellmanCryptoProvider(byte[] cryptoKey) { }

	private BigInteger CalculatePublicKey() { }

	private BigInteger CalculateSharedKey(BigInteger otherPartyPublicKey) { }

	public byte[] Decrypt(byte[] data) { }

	public byte[] Decrypt(byte[] data, int offset, int count) { }

	public void DeriveSharedKey(byte[] otherPartyPublicKey) { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	public byte[] Encrypt(byte[] data) { }

	public byte[] Encrypt(byte[] data, int offset, int count) { }

	private BigInteger GenerateRandomSecret(int secretLength) { }

	public bool get_IsInitialized() { }

	public byte[] get_PublicKey() { }

	private byte[] MsBigIntArrayToPhotonBigIntArray(byte[] array) { }

	private byte[] PhotonBigIntArrayToMsBigIntArray(byte[] array) { }

}

