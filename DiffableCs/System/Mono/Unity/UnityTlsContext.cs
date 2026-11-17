namespace Mono.Unity;

internal class UnityTlsContext : MobileTlsContext
{
	private unitytls_tlsctx* tlsContext; //Field offset: 0x58
	private unitytls_x509list* requestedClientCertChain; //Field offset: 0x60
	private unitytls_key* requestedClientKey; //Field offset: 0x68
	private unitytls_tlsctx_read_callback readCallback; //Field offset: 0x70
	private unitytls_tlsctx_write_callback writeCallback; //Field offset: 0x78
	private unitytls_tlsctx_certificate_callback certificateCallback; //Field offset: 0x80
	private unitytls_tlsctx_x509verify_callback verifyCallback; //Field offset: 0x88
	private X509Certificate localClientCertificate; //Field offset: 0x90
	private X509Certificate2 remoteCertificate; //Field offset: 0x98
	private MonoTlsConnectionInfo connectioninfo; //Field offset: 0xA0
	private bool isAuthenticated; //Field offset: 0xA8
	private bool hasContext; //Field offset: 0xA9
	private bool closedGraceful; //Field offset: 0xAA
	private byte[] writeBuffer; //Field offset: 0xB0
	private byte[] readBuffer; //Field offset: 0xB8
	private GCHandle handle; //Field offset: 0xC0
	private Exception lastException; //Field offset: 0xC8

	public override bool IsAuthenticated
	{
		 get { } //Length: 8
	}

	internal override X509Certificate LocalClientCertificate
	{
		 get { } //Length: 8
	}

	public override X509Certificate2 RemoteCertificate
	{
		 get { } //Length: 8
	}

	public UnityTlsContext(MobileAuthenticatedStream parent, MonoSslAuthenticationOptions options) { }

	[MonoPInvokeCallback(typeof(unitytls_tlsctx_certificate_callback))]
	private static void CertificateCallback(void* userData, unitytls_tlsctx* ctx, byte* cn, nint cnLen, unitytls_x509name* caList, nint caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState) { }

	private void CertificateCallback(unitytls_tlsctx* ctx, byte* cn, nint cnLen, unitytls_x509name* caList, nint caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState) { }

	protected override void Dispose(bool disposing) { }

	private static void ExtractNativeKeyAndChainFromManagedCertificate(X509Certificate cert, unitytls_errorstate* errorState, out unitytls_x509list* nativeCertChain, out unitytls_key* nativeKey) { }

	public override void FinishHandshake() { }

	public override bool get_IsAuthenticated() { }

	internal override X509Certificate get_LocalClientCertificate() { }

	public override X509Certificate2 get_RemoteCertificate() { }

	public override bool PendingRenegotiation() { }

	public override bool ProcessHandshake() { }

	public override ValueTuple<int, bool> Read(byte[] buffer, int offset, int count) { }

	[MonoPInvokeCallback(typeof(unitytls_tlsctx_read_callback))]
	private static nint ReadCallback(void* userData, byte* buffer, nint bufferLen, unitytls_errorstate* errorState) { }

	private nint ReadCallback(byte* buffer, nint bufferLen, unitytls_errorstate* errorState) { }

	public override void Renegotiate() { }

	public override void Shutdown() { }

	public override void StartHandshake() { }

	[MonoPInvokeCallback(typeof(unitytls_tlsctx_x509verify_callback))]
	private static unitytls_x509verify_result VerifyCallback(void* userData, unitytls_x509list_ref chain, unitytls_errorstate* errorState) { }

	private unitytls_x509verify_result VerifyCallback(unitytls_x509list_ref chain, unitytls_errorstate* errorState) { }

	public override ValueTuple<int, bool> Write(byte[] buffer, int offset, int count) { }

	[MonoPInvokeCallback(typeof(unitytls_tlsctx_write_callback))]
	private static nint WriteCallback(void* userData, byte* data, nint bufferLen, unitytls_errorstate* errorState) { }

	private nint WriteCallback(byte* data, nint bufferLen, unitytls_errorstate* errorState) { }

}

