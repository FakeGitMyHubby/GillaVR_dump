namespace Mono.Unity;

internal class X509ChainImplUnityTls : X509ChainImpl
{
	private X509ChainElementCollection elements; //Field offset: 0x10
	private unitytls_x509list* ownedList; //Field offset: 0x18
	private unitytls_x509list_ref nativeCertificateChain; //Field offset: 0x20
	private X509ChainPolicy policy; //Field offset: 0x28
	private List<X509ChainStatus> chainStatusList; //Field offset: 0x30
	private bool reverseOrder; //Field offset: 0x38

	public override X509ChainElementCollection ChainElements
	{
		 get { } //Length: 760
	}

	public override X509ChainPolicy ChainPolicy
	{
		 get { } //Length: 8
	}

	public override bool IsValid
	{
		 get { } //Length: 40
	}

	internal unitytls_x509list_ref NativeCertificateChain
	{
		 get { } //Length: 8
	}

	internal X509ChainImplUnityTls(unitytls_x509list_ref nativeCertificateChain, bool reverseOrder = null) { }

	internal X509ChainImplUnityTls(unitytls_x509list* ownedList, unitytls_errorstate* errorState, bool reverseOrder = null) { }

	public override void AddStatus(X509ChainStatusFlags error) { }

	public override bool Build(X509Certificate2 certificate) { }

	protected override void Dispose(bool disposing) { }

	public override X509ChainElementCollection get_ChainElements() { }

	public override X509ChainPolicy get_ChainPolicy() { }

	public override bool get_IsValid() { }

	internal unitytls_x509list_ref get_NativeCertificateChain() { }

	public override void Reset() { }

}

