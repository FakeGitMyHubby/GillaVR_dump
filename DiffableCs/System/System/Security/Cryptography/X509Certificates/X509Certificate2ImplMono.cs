namespace System.Security.Cryptography.X509Certificates;

internal class X509Certificate2ImplMono : X509Certificate2ImplUnix
{
	private static string empty_error; //Field offset: 0x0
	private static byte[] signedData; //Field offset: 0x8
	private X509CertificateImplCollection intermediateCerts; //Field offset: 0xB0
	private X509Certificate _cert; //Field offset: 0xB8

	private X509Certificate Cert
	{
		 get { } //Length: 28
	}

	public override bool HasPrivateKey
	{
		 get { } //Length: 36
	}

	internal override X509CertificateImplCollection IntermediateCertificates
	{
		 get { } //Length: 8
	}

	public override bool IsValid
	{
		 get { } //Length: 16
	}

	internal X509Certificate MonoCertificate
	{
		 get { } //Length: 8
	}

	public override AsymmetricAlgorithm PrivateKey
	{
		 get { } //Length: 1064
		 set { } //Length: 392
	}

	private static X509Certificate2ImplMono() { }

	public X509Certificate2ImplMono(X509Certificate cert) { }

	private X509Certificate2ImplMono(X509Certificate2ImplMono other) { }

	public X509Certificate2ImplMono(byte[] rawData, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	public override X509CertificateImpl Clone() { }

	private X509Certificate get_Cert() { }

	public override bool get_HasPrivateKey() { }

	internal override X509CertificateImplCollection get_IntermediateCertificates() { }

	public override bool get_IsValid() { }

	internal X509Certificate get_MonoCertificate() { }

	public override AsymmetricAlgorithm get_PrivateKey() { }

	public override DSA GetDSAPrivateKey() { }

	protected override byte[] GetRawCertData() { }

	public override RSA GetRSAPrivateKey() { }

	private X509Certificate ImportPkcs12(byte[] rawData, SafePasswordHandle password) { }

	private X509Certificate ImportPkcs12(byte[] rawData, string password) { }

	public override void set_PrivateKey(AsymmetricAlgorithm value) { }

	[MonoTODO("by default this depends on the incomplete X509Chain")]
	public override bool Verify(X509Certificate2 thisCertificate) { }

}

