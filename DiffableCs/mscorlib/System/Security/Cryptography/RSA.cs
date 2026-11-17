namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class RSA : AsymmetricAlgorithm
{

	public override string KeyExchangeAlgorithm
	{
		 get { } //Length: 64
	}

	public override string SignatureAlgorithm
	{
		 get { } //Length: 64
	}

	protected RSA() { }

	public static RSA Create() { }

	public static RSA Create(string algName) { }

	public static RSA Create(RSAParameters parameters) { }

	public static RSA Create(int keySizeInBits) { }

	public virtual byte[] Decrypt(byte[] data, RSAEncryptionPadding padding) { }

	public virtual byte[] DecryptValue(byte[] rgb) { }

	private static Exception DerivedClassMustOverride() { }

	public virtual byte[] Encrypt(byte[] data, RSAEncryptionPadding padding) { }

	public virtual byte[] EncryptValue(byte[] rgb) { }

	public abstract RSAParameters ExportParameters(bool includePrivateParameters) { }

	public virtual byte[] ExportRSAPrivateKey() { }

	public virtual byte[] ExportRSAPublicKey() { }

	public override void FromXmlString(string xmlString) { }

	public override string get_KeyExchangeAlgorithm() { }

	public override string get_SignatureAlgorithm() { }

	internal static Exception HashAlgorithmNameNullOrEmpty() { }

	protected virtual byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm) { }

	protected virtual byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	public abstract void ImportParameters(RSAParameters parameters) { }

	public virtual void ImportRSAPrivateKey(ReadOnlySpan<byte> source, out int bytesRead) { }

	public virtual void ImportRSAPublicKey(ReadOnlySpan<byte> source, out int bytesRead) { }

	public virtual byte[] SignData(Stream data, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public virtual byte[] SignData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public byte[] SignData(byte[] data, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public virtual byte[] SignHash(byte[] hash, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public override string ToXmlString(bool includePrivateParameters) { }

	public virtual bool TryDecrypt(ReadOnlySpan<byte> data, Span<byte> destination, RSAEncryptionPadding padding, out int bytesWritten) { }

	public virtual bool TryEncrypt(ReadOnlySpan<byte> data, Span<byte> destination, RSAEncryptionPadding padding, out int bytesWritten) { }

	public virtual bool TryExportRSAPrivateKey(Span<byte> destination, out int bytesWritten) { }

	public virtual bool TryExportRSAPublicKey(Span<byte> destination, out int bytesWritten) { }

	protected virtual bool TryHashData(ReadOnlySpan<byte> data, Span<byte> destination, HashAlgorithmName hashAlgorithm, out int bytesWritten) { }

	public virtual bool TrySignData(ReadOnlySpan<byte> data, Span<byte> destination, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding, out int bytesWritten) { }

	public virtual bool TrySignHash(ReadOnlySpan<byte> hash, Span<byte> destination, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding, out int bytesWritten) { }

	public virtual bool VerifyData(ReadOnlySpan<byte> data, ReadOnlySpan<byte> signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public bool VerifyData(Stream data, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public bool VerifyData(byte[] data, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public virtual bool VerifyData(byte[] data, int offset, int count, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public virtual bool VerifyHash(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	public virtual bool VerifyHash(byte[] hash, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

}

