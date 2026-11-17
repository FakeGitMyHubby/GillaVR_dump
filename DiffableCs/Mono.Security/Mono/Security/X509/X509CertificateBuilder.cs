namespace Mono.Security.X509;

public class X509CertificateBuilder : X509Builder
{
	private byte version; //Field offset: 0x18
	private byte[] sn; //Field offset: 0x20
	private string issuer; //Field offset: 0x28
	private DateTime notBefore; //Field offset: 0x30
	private DateTime notAfter; //Field offset: 0x38
	private string subject; //Field offset: 0x40
	private AsymmetricAlgorithm aa; //Field offset: 0x48
	private byte[] issuerUniqueID; //Field offset: 0x50
	private byte[] subjectUniqueID; //Field offset: 0x58
	private X509ExtensionCollection extensions; //Field offset: 0x60

	public X509ExtensionCollection Extensions
	{
		 get { } //Length: 8
	}

	public string IssuerName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte[] IssuerUniqueId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime NotAfter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime NotBefore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte[] SerialNumber
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string SubjectName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AsymmetricAlgorithm SubjectPublicKey
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte[] SubjectUniqueId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte Version
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public X509CertificateBuilder() { }

	public X509CertificateBuilder(byte version) { }

	public X509ExtensionCollection get_Extensions() { }

	public string get_IssuerName() { }

	public byte[] get_IssuerUniqueId() { }

	public DateTime get_NotAfter() { }

	public DateTime get_NotBefore() { }

	public byte[] get_SerialNumber() { }

	public string get_SubjectName() { }

	public AsymmetricAlgorithm get_SubjectPublicKey() { }

	public byte[] get_SubjectUniqueId() { }

	public byte get_Version() { }

	public void set_IssuerName(string value) { }

	public void set_IssuerUniqueId(byte[] value) { }

	public void set_NotAfter(DateTime value) { }

	public void set_NotBefore(DateTime value) { }

	public void set_SerialNumber(byte[] value) { }

	public void set_SubjectName(string value) { }

	public void set_SubjectPublicKey(AsymmetricAlgorithm value) { }

	public void set_SubjectUniqueId(byte[] value) { }

	public void set_Version(byte value) { }

	private ASN1 SubjectPublicKeyInfo() { }

	protected override ASN1 ToBeSigned(string oid) { }

	private byte[] UniqueIdentifier(byte[] id) { }

}

