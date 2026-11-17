namespace Mono.Net.Security;

internal abstract class MobileTlsContext : T
{
	private ChainValidationHelper certificateValidator; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MonoSslAuthenticationOptions <Options>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly MobileAuthenticatedStream <Parent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsServer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <TargetHost>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <ServerName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <AskForClientCertificate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly SslProtocols <EnabledProtocols>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly X509CertificateCollection <ClientCertificates>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private X509Certificate <LocalServerCertificate>k__BackingField; //Field offset: 0x50

	protected bool AskForClientCertificate
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected X509CertificateCollection ClientCertificates
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public abstract bool IsAuthenticated
	{
		 get { } //Length: 0
	}

	public bool IsServer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal abstract X509Certificate LocalClientCertificate
	{
		 get { } //Length: 0
	}

	internal X509Certificate LocalServerCertificate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal MobileAuthenticatedStream Parent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public abstract X509Certificate2 RemoteCertificate
	{
		 get { } //Length: 0
	}

	protected string ServerName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MonoTlsSettings Settings
	{
		 get { } //Length: 24
	}

	internal string TargetHost
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected MobileTlsContext(MobileAuthenticatedStream parent, MonoSslAuthenticationOptions options) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public abstract void FinishHandshake() { }

	[CompilerGenerated]
	protected bool get_AskForClientCertificate() { }

	[CompilerGenerated]
	protected X509CertificateCollection get_ClientCertificates() { }

	public abstract bool get_IsAuthenticated() { }

	[CompilerGenerated]
	public bool get_IsServer() { }

	internal abstract X509Certificate get_LocalClientCertificate() { }

	[CompilerGenerated]
	internal X509Certificate get_LocalServerCertificate() { }

	[CompilerGenerated]
	internal MobileAuthenticatedStream get_Parent() { }

	public abstract X509Certificate2 get_RemoteCertificate() { }

	[CompilerGenerated]
	protected string get_ServerName() { }

	public MonoTlsSettings get_Settings() { }

	[CompilerGenerated]
	internal string get_TargetHost() { }

	public abstract bool PendingRenegotiation() { }

	public abstract bool ProcessHandshake() { }

	public abstract ValueTuple<int, bool> Read(byte[] buffer, int offset, int count) { }

	public abstract void Renegotiate() { }

	protected X509Certificate SelectClientCertificate(string[] acceptableIssuers) { }

	[CompilerGenerated]
	private void set_LocalServerCertificate(X509Certificate value) { }

	public abstract void Shutdown() { }

	public abstract void StartHandshake() { }

	protected bool ValidateCertificate(X509Certificate2 leaf, X509Chain chain) { }

	public abstract ValueTuple<int, bool> Write(byte[] buffer, int offset, int count) { }

}

