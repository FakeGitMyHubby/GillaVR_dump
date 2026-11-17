namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class DSA : AsymmetricAlgorithm
{

	protected DSA() { }

	public static DSA Create(DSAParameters parameters) { }

	public static DSA Create(int keySizeInBits) { }

	public static DSA Create(string algName) { }

	public static DSA Create() { }

	public abstract byte[] CreateSignature(byte[] rgbHash) { }

	private static Exception DerivedClassMustOverride() { }

	public abstract DSAParameters ExportParameters(bool includePrivateParameters) { }

	public override void FromXmlString(string xmlString) { }

	internal static Exception HashAlgorithmNameNullOrEmpty() { }

	protected virtual byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	protected virtual byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm) { }

	public abstract void ImportParameters(DSAParameters parameters) { }

	public virtual byte[] SignData(Stream data, HashAlgorithmName hashAlgorithm) { }

	public virtual byte[] SignData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	public byte[] SignData(byte[] data, HashAlgorithmName hashAlgorithm) { }

	public override string ToXmlString(bool includePrivateParameters) { }

	public virtual bool TryCreateSignature(ReadOnlySpan<byte> hash, Span<byte> destination, out int bytesWritten) { }

	protected virtual bool TryHashData(ReadOnlySpan<byte> data, Span<byte> destination, HashAlgorithmName hashAlgorithm, out int bytesWritten) { }

	public virtual bool TrySignData(ReadOnlySpan<byte> data, Span<byte> destination, HashAlgorithmName hashAlgorithm, out int bytesWritten) { }

	public virtual bool VerifyData(Stream data, byte[] signature, HashAlgorithmName hashAlgorithm) { }

	public virtual bool VerifyData(byte[] data, int offset, int count, byte[] signature, HashAlgorithmName hashAlgorithm) { }

	public bool VerifyData(byte[] data, byte[] signature, HashAlgorithmName hashAlgorithm) { }

	public virtual bool VerifyData(ReadOnlySpan<byte> data, ReadOnlySpan<byte> signature, HashAlgorithmName hashAlgorithm) { }

	public abstract bool VerifySignature(byte[] rgbHash, byte[] rgbSignature) { }

	public virtual bool VerifySignature(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature) { }

}

