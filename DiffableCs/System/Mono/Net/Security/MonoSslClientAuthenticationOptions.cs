namespace Mono.Net.Security;

internal sealed class MonoSslClientAuthenticationOptions : MonoSslAuthenticationOptions
{
	[CompilerGenerated]
	private readonly SslClientAuthenticationOptions <Options>k__BackingField; //Field offset: 0x18

	public override X509RevocationMode CertificateRevocationCheckMode
	{
		 set { } //Length: 24
	}

	public override bool ClientCertificateRequired
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public override X509CertificateCollection ClientCertificates
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override SslProtocols EnabledSslProtocols
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override EncryptionPolicy EncryptionPolicy
	{
		 set { } //Length: 24
	}

	public SslClientAuthenticationOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override X509Certificate ServerCertificate
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public override bool ServerMode
	{
		 get { } //Length: 8
	}

	public override string TargetHost
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public MonoSslClientAuthenticationOptions() { }

	public override bool get_ClientCertificateRequired() { }

	public override X509CertificateCollection get_ClientCertificates() { }

	public override SslProtocols get_EnabledSslProtocols() { }

	[CompilerGenerated]
	public SslClientAuthenticationOptions get_Options() { }

	public override X509Certificate get_ServerCertificate() { }

	public override bool get_ServerMode() { }

	public override string get_TargetHost() { }

	public override void set_CertificateRevocationCheckMode(X509RevocationMode value) { }

	public override void set_ClientCertificateRequired(bool value) { }

	public override void set_ClientCertificates(X509CertificateCollection value) { }

	public override void set_EnabledSslProtocols(SslProtocols value) { }

	public override void set_EncryptionPolicy(EncryptionPolicy value) { }

	public override void set_ServerCertificate(X509Certificate value) { }

	public override void set_TargetHost(string value) { }

}

