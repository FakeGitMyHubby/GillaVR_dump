namespace System.Security.Cryptography;

public sealed class PbeParameters
{
	private readonly PbeEncryptionAlgorithm <EncryptionAlgorithm>k__BackingField; //Field offset: 0x10
	private readonly HashAlgorithmName <HashAlgorithm>k__BackingField; //Field offset: 0x18
	private readonly int <IterationCount>k__BackingField; //Field offset: 0x20

	public PbeEncryptionAlgorithm EncryptionAlgorithm
	{
		 get { } //Length: 8
	}

	public HashAlgorithmName HashAlgorithm
	{
		 get { } //Length: 8
	}

	public int IterationCount
	{
		 get { } //Length: 8
	}

	public PbeParameters(PbeEncryptionAlgorithm encryptionAlgorithm, HashAlgorithmName hashAlgorithm, int iterationCount) { }

	public PbeEncryptionAlgorithm get_EncryptionAlgorithm() { }

	public HashAlgorithmName get_HashAlgorithm() { }

	public int get_IterationCount() { }

}

