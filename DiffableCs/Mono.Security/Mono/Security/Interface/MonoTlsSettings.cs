namespace Mono.Security.Interface;

public sealed class MonoTlsSettings
{
	private static MonoTlsSettings defaultSettings; //Field offset: 0x0
	private MonoRemoteCertificateValidationCallback <RemoteCertificateValidationCallback>k__BackingField; //Field offset: 0x10
	private MonoLocalCertificateSelectionCallback <ClientCertificateSelectionCallback>k__BackingField; //Field offset: 0x18
	private Nullable<DateTime> <CertificateValidationTime>k__BackingField; //Field offset: 0x20
	private X509CertificateCollection <TrustAnchors>k__BackingField; //Field offset: 0x30
	private object <UserSettings>k__BackingField; //Field offset: 0x38
	private string[] <CertificateSearchPaths>k__BackingField; //Field offset: 0x40
	private bool <SendCloseNotify>k__BackingField; //Field offset: 0x48
	private string[] <ClientCertificateIssuers>k__BackingField; //Field offset: 0x50
	private bool <DisallowUnauthenticatedCertificateRequest>k__BackingField; //Field offset: 0x58
	private Nullable<TlsProtocols> <EnabledProtocols>k__BackingField; //Field offset: 0x5C
	private CipherSuiteCode[] <EnabledCiphers>k__BackingField; //Field offset: 0x68
	private bool cloned; //Field offset: 0x70
	private bool checkCertName; //Field offset: 0x71
	private bool checkCertRevocationStatus; //Field offset: 0x72
	private Nullable<bool> useServicePointManagerCallback; //Field offset: 0x73
	private bool skipSystemValidators; //Field offset: 0x75
	private bool callbackNeedsChain; //Field offset: 0x76
	private ICertificateValidator certificateValidator; //Field offset: 0x78

	public bool CallbackNeedsCertificateChain
	{
		 get { } //Length: 8
	}

	internal string[] CertificateSearchPaths
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<DateTime> CertificateValidationTime
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public ICertificateValidator CertificateValidator
	{
		 get { } //Length: 8
	}

	public string[] ClientCertificateIssuers
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MonoLocalCertificateSelectionCallback ClientCertificateSelectionCallback
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public static MonoTlsSettings DefaultSettings
	{
		 get { } //Length: 140
	}

	public bool DisallowUnauthenticatedCertificateRequest
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public CipherSuiteCode[] EnabledCiphers
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<TlsProtocols> EnabledProtocols
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MonoRemoteCertificateValidationCallback RemoteCertificateValidationCallback
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool SendCloseNotify
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public X509CertificateCollection TrustAnchors
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public object UserSettings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> UseServicePointManagerCallback
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private MonoTlsSettings(MonoTlsSettings other) { }

	public MonoTlsSettings() { }

	public MonoTlsSettings Clone() { }

	public MonoTlsSettings CloneWithValidator(ICertificateValidator validator) { }

	public static MonoTlsSettings CopyDefaultSettings() { }

	public bool get_CallbackNeedsCertificateChain() { }

	internal string[] get_CertificateSearchPaths() { }

	public Nullable<DateTime> get_CertificateValidationTime() { }

	public ICertificateValidator get_CertificateValidator() { }

	public string[] get_ClientCertificateIssuers() { }

	public MonoLocalCertificateSelectionCallback get_ClientCertificateSelectionCallback() { }

	public static MonoTlsSettings get_DefaultSettings() { }

	public bool get_DisallowUnauthenticatedCertificateRequest() { }

	public CipherSuiteCode[] get_EnabledCiphers() { }

	public Nullable<TlsProtocols> get_EnabledProtocols() { }

	public MonoRemoteCertificateValidationCallback get_RemoteCertificateValidationCallback() { }

	internal bool get_SendCloseNotify() { }

	public X509CertificateCollection get_TrustAnchors() { }

	public object get_UserSettings() { }

	public Nullable<bool> get_UseServicePointManagerCallback() { }

	internal void set_CertificateSearchPaths(string[] value) { }

	public void set_CertificateValidationTime(Nullable<DateTime> value) { }

	public void set_ClientCertificateIssuers(string[] value) { }

	public void set_ClientCertificateSelectionCallback(MonoLocalCertificateSelectionCallback value) { }

	public void set_DisallowUnauthenticatedCertificateRequest(bool value) { }

	public void set_EnabledCiphers(CipherSuiteCode[] value) { }

	public void set_EnabledProtocols(Nullable<TlsProtocols> value) { }

	public void set_RemoteCertificateValidationCallback(MonoRemoteCertificateValidationCallback value) { }

	internal void set_SendCloseNotify(bool value) { }

	public void set_TrustAnchors(X509CertificateCollection value) { }

	public void set_UserSettings(object value) { }

	public void set_UseServicePointManagerCallback(Nullable<bool> value) { }

}

