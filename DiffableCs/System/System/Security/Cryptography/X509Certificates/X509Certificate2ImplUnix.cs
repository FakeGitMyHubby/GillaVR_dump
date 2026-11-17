namespace System.Security.Cryptography.X509Certificates;

internal abstract class X509Certificate2ImplUnix : X509Certificate2Impl
{
	private bool readCertData; //Field offset: 0x10
	private CertificateData certData; //Field offset: 0x18

	public sealed override IEnumerable<X509Extension> Extensions
	{
		 get { } //Length: 24
	}

	public sealed override string Issuer
	{
		 get { } //Length: 40
	}

	public sealed override X500DistinguishedName IssuerName
	{
		 get { } //Length: 24
	}

	public sealed override string KeyAlgorithm
	{
		 get { } //Length: 24
	}

	public sealed override byte[] KeyAlgorithmParameters
	{
		 get { } //Length: 24
	}

	public sealed override DateTime NotAfter
	{
		 get { } //Length: 96
	}

	public sealed override DateTime NotBefore
	{
		 get { } //Length: 96
	}

	public sealed override byte[] PublicKeyValue
	{
		 get { } //Length: 24
	}

	public sealed override byte[] RawData
	{
		 get { } //Length: 24
	}

	public sealed override byte[] SerialNumber
	{
		 get { } //Length: 24
	}

	public sealed override string SignatureAlgorithm
	{
		 get { } //Length: 24
	}

	public sealed override string Subject
	{
		 get { } //Length: 40
	}

	public sealed override X500DistinguishedName SubjectName
	{
		 get { } //Length: 24
	}

	public sealed override byte[] Thumbprint
	{
		 get { } //Length: 364
	}

	public sealed override int Version
	{
		 get { } //Length: 28
	}

	protected X509Certificate2ImplUnix() { }

	public sealed override void AppendPrivateKeyInfo(StringBuilder sb) { }

	private void EnsureCertData() { }

	public sealed override IEnumerable<X509Extension> get_Extensions() { }

	public sealed override string get_Issuer() { }

	public sealed override X500DistinguishedName get_IssuerName() { }

	public sealed override string get_KeyAlgorithm() { }

	public sealed override byte[] get_KeyAlgorithmParameters() { }

	public sealed override DateTime get_NotAfter() { }

	public sealed override DateTime get_NotBefore() { }

	public sealed override byte[] get_PublicKeyValue() { }

	public sealed override byte[] get_RawData() { }

	public sealed override byte[] get_SerialNumber() { }

	public sealed override string get_SignatureAlgorithm() { }

	public sealed override string get_Subject() { }

	public sealed override X500DistinguishedName get_SubjectName() { }

	public sealed override byte[] get_Thumbprint() { }

	public sealed override int get_Version() { }

	public sealed override string GetNameInfo(X509NameType nameType, bool forIssuer) { }

	protected abstract byte[] GetRawCertData() { }

}

