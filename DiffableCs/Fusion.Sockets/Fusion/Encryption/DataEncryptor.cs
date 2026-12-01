namespace Fusion.Encryption;

public class DataEncryptor : NativeArray<BackgroundRepeatInstance>, T
{
	private const int TempBufferLength = null; //Field offset: 0x0
	private const int AesKeySize = null; //Field offset: 0x0
	private const int HMACKeySize = null; //Field offset: 0x0
	private const int IVSize = null; //Field offset: 0x0
	private const int HASHSize = null; //Field offset: 0x0
	private Aes _cryptoProvider; //Field offset: 0x10
	private HMACSHA256 _hmacsha256; //Field offset: 0x18
	private RandomNumberGenerator _rng; //Field offset: 0x20
	private byte[] _encryptBufferEncrypt; //Field offset: 0x28
	private byte[] _encryptBufferDecrypt; //Field offset: 0x30
	private byte[] _aesKey; //Field offset: 0x38
	private readonly byte[] _ivEncryptBuffer; //Field offset: 0x40
	private readonly byte[] _ivDecryptBuffer; //Field offset: 0x48

	public DataEncryptor() { }

	private static Aes BuildAesProvider(byte[] key) { }

	private static HMACSHA256 BuildHMACSHA256(byte[] key) { }

	public bool ComputeHash(byte* buffer, ref int bufferLength, int capacity) { }

	public bool DecryptData(byte* buffer, ref int bufferLength, int capacity) { }

	public void Dispose() { }

	public bool EncryptData(byte* buffer, ref int bufferLength, int capacity) { }

	public byte[] GenerateKey() { }

	private byte[] GetBufferDecrypt() { }

	private byte[] GetBufferEncrypt() { }

	public void Setup(byte[] key) { }

	public bool ValidateKey(byte[] key) { }

	public bool VerifyHash(byte* buffer, ref int bufferLength, int capacity) { }

}

