namespace Mono.Unity;

internal class UnityTlsProvider : MobileTlsProvider
{

	public override Guid ID
	{
		 get { } //Length: 88
	}

	public override string Name
	{
		 get { } //Length: 64
	}

	public override SslProtocols SupportedProtocols
	{
		 get { } //Length: 8
	}

	internal override bool SupportsCleanShutdown
	{
		 get { } //Length: 8
	}

	public override bool SupportsConnectionInfo
	{
		 get { } //Length: 8
	}

	public override bool SupportsMonoExtensions
	{
		 get { } //Length: 8
	}

	public override bool SupportsSslStream
	{
		 get { } //Length: 8
	}

	public UnityTlsProvider() { }

	internal override MobileAuthenticatedStream CreateSslStream(SslStream sslStream, Stream innerStream, bool leaveInnerStreamOpen, MonoTlsSettings settings) { }

	public override Guid get_ID() { }

	public override string get_Name() { }

	public override SslProtocols get_SupportedProtocols() { }

	internal override bool get_SupportsCleanShutdown() { }

	public override bool get_SupportsConnectionInfo() { }

	public override bool get_SupportsMonoExtensions() { }

	public override bool get_SupportsSslStream() { }

	internal override bool ValidateCertificate(ChainValidationHelper validator, string targetHost, bool serverMode, X509CertificateCollection certificates, bool wantsChain, ref X509Chain chain, ref SslPolicyErrors errors, ref int status11) { }

	[MonoPInvokeCallback(typeof(unitytls_x509verify_callback))]
	private static unitytls_x509verify_result x509verify_callback(void* userData, unitytls_x509_ref cert, unitytls_x509verify_result result, unitytls_errorstate* errorState) { }

}

