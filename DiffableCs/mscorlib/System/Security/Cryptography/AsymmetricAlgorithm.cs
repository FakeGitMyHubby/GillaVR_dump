namespace System.Security.Cryptography;

public abstract class AsymmetricAlgorithm : IConstructor<Vector2Int>
{
	protected int KeySizeValue; //Field offset: 0x10
	protected KeySizes[] LegalKeySizesValue; //Field offset: 0x18

	public virtual string KeyExchangeAlgorithm
	{
		 get { } //Length: 56
	}

	public virtual int KeySize
	{
		 get { } //Length: 8
		 set { } //Length: 232
	}

	public virtual KeySizes[] LegalKeySizes
	{
		 get { } //Length: 120
	}

	public virtual string SignatureAlgorithm
	{
		 get { } //Length: 56
	}

	protected AsymmetricAlgorithm() { }

	public void Clear() { }

	public static AsymmetricAlgorithm Create(string algName) { }

	public static AsymmetricAlgorithm Create() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual byte[] ExportEncryptedPkcs8PrivateKey(ReadOnlySpan<byte> passwordBytes, PbeParameters pbeParameters) { }

	public virtual byte[] ExportEncryptedPkcs8PrivateKey(ReadOnlySpan<char> password, PbeParameters pbeParameters) { }

	public virtual byte[] ExportPkcs8PrivateKey() { }

	public virtual byte[] ExportSubjectPublicKeyInfo() { }

	public virtual void FromXmlString(string xmlString) { }

	public virtual string get_KeyExchangeAlgorithm() { }

	public virtual int get_KeySize() { }

	public virtual KeySizes[] get_LegalKeySizes() { }

	public virtual string get_SignatureAlgorithm() { }

	public virtual void ImportEncryptedPkcs8PrivateKey(ReadOnlySpan<char> password, ReadOnlySpan<byte> source, out int bytesRead) { }

	public virtual void ImportEncryptedPkcs8PrivateKey(ReadOnlySpan<byte> passwordBytes, ReadOnlySpan<byte> source, out int bytesRead) { }

	public virtual void ImportPkcs8PrivateKey(ReadOnlySpan<byte> source, out int bytesRead) { }

	public virtual void ImportSubjectPublicKeyInfo(ReadOnlySpan<byte> source, out int bytesRead) { }

	public virtual void set_KeySize(int value) { }

	public virtual string ToXmlString(bool includePrivateParameters) { }

	public virtual bool TryExportEncryptedPkcs8PrivateKey(ReadOnlySpan<byte> passwordBytes, PbeParameters pbeParameters, Span<byte> destination, out int bytesWritten) { }

	public virtual bool TryExportEncryptedPkcs8PrivateKey(ReadOnlySpan<char> password, PbeParameters pbeParameters, Span<byte> destination, out int bytesWritten) { }

	public virtual bool TryExportPkcs8PrivateKey(Span<byte> destination, out int bytesWritten) { }

	public virtual bool TryExportSubjectPublicKeyInfo(Span<byte> destination, out int bytesWritten) { }

}

