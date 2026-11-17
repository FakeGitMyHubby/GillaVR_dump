namespace Mono.Net.Security;

internal class ChainValidationHelper : T
{
	[CompilerGenerated]
	private struct <InnerRead>d__25 : TValue
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable<int>> <>t__builder; //Field offset: 0x8
		public AsyncProtocolRequest <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private Nullable<int> <totalRead>5__2; //Field offset: 0x30
		private int <requestedSize>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly WeakReference<SslStream> owner; //Field offset: 0x10
	private readonly MonoTlsSettings settings; //Field offset: 0x18
	private readonly MobileTlsProvider provider; //Field offset: 0x20
	private readonly ServerCertValidationCallback certValidationCallback; //Field offset: 0x28
	private readonly LocalCertSelectionCallback certSelectionCallback; //Field offset: 0x30
	private readonly MonoTlsStream tlsStream; //Field offset: 0x38
	private readonly HttpWebRequest request; //Field offset: 0x40

	public MonoTlsSettings Settings
	{
		 get { } //Length: 8
	}

	private ChainValidationHelper(SslStream owner, MobileTlsProvider provider, MonoTlsSettings settings, bool cloneSettings, MonoTlsStream stream) { }

	internal static ChainValidationHelper Create(MobileTlsProvider provider, ref MonoTlsSettings settings, MonoTlsStream stream) { }

	private static X509Certificate DefaultSelectionCallback(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers) { }

	public MonoTlsSettings get_Settings() { }

	internal static ChainValidationHelper GetInternalValidator(SslStream owner, MobileTlsProvider provider, MonoTlsSettings settings) { }

	private static ServerCertValidationCallback GetValidationCallback(MonoTlsSettings settings) { }

	private bool InvokeCallback(X509Certificate leaf, X509Chain chain, SslPolicyErrors errors) { }

	public bool SelectClientCertificate(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers, out X509Certificate clientCertificate) { }

	public ValidationResult ValidateCertificate(string host, bool serverMode, X509Certificate leaf, X509Chain chain) { }

	private ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors) { }

	private ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, ref X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors) { }

}

