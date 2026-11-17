namespace Fusion.Encryption;

internal class EncryptionManager`2 : IEnumerable<BillingPlan>
{
	private readonly Dictionary<THandler, TEncryption> _cyphers; //Field offset: 0x0

	public EncryptionManager`2() { }

	public bool ComputeHash(THandler handle, byte* buffer, ref int length, int capacity) { }

	public bool Decrypt(THandler handle, byte* buffer, ref int length, int capacity) { }

	public void DeleteEncryptionKey(THandler handle) { }

	public void Dispose() { }

	public bool Encrypt(THandler handle, byte* buffer, ref int length, int capacity) { }

	public byte[] GenerateKey() { }

	public bool HasEncryptionForHandle(THandler handle) { }

	public void RegisterEncryptionKey(THandler handle, byte[] key) { }

	public bool Unwrap(THandler handle, byte* buffer, ref int length, int capacity) { }

	public bool ValidateKey(byte[] key) { }

	public bool VerifyHash(THandler handle, byte* buffer, ref int length, int capacity) { }

	public bool Wrap(THandler handle, byte* buffer, ref int length, int capacity) { }

}

