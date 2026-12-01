namespace Fusion.Encryption;

internal class EncryptionManager`2 : T
{
	private readonly Dictionary<T, T> _cyphers; //Field offset: 0x0

	public EncryptionManager`2() { }

	public bool ComputeHash(T handle, byte* buffer, ref int length, int capacity) { }

	public bool Decrypt(T handle, byte* buffer, ref int length, int capacity) { }

	public void DeleteEncryptionKey(T handle) { }

	public void Dispose() { }

	public bool Encrypt(T handle, byte* buffer, ref int length, int capacity) { }

	public byte[] GenerateKey() { }

	public bool HasEncryptionForHandle(T handle) { }

	public void RegisterEncryptionKey(T handle, byte[] key) { }

	public bool Unwrap(T handle, byte* buffer, ref int length, int capacity) { }

	public bool ValidateKey(byte[] key) { }

	public bool VerifyHash(T handle, byte* buffer, ref int length, int capacity) { }

	public bool Wrap(T handle, byte* buffer, ref int length, int capacity) { }

}

