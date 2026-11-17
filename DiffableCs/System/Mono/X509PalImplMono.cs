namespace Mono;

internal class X509PalImplMono : X509PalImpl
{

	public X509PalImplMono() { }

	public override X509CertificateImpl Import(byte[] data) { }

	public override X509Certificate2Impl Import(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	public override X509Certificate2Impl Import(X509Certificate cert) { }

}

