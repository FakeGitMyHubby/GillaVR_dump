namespace Fusion.Encryption;

public interface IDataEncryption : NativeArray<TessellationJobParameters>
{

	public bool ComputeHash(byte* buffer, ref int bufferLength, int capacity) { }

	public bool DecryptData(byte* buffer, ref int bufferLength, int capacity) { }

	public bool EncryptData(byte* buffer, ref int bufferLength, int capacity) { }

	public byte[] GenerateKey() { }

	public void Setup(byte[] key) { }

	public bool ValidateKey(byte[] key) { }

	public bool VerifyHash(byte* buffer, ref int bufferLength, int capacity) { }

}

