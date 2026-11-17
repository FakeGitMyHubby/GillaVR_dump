namespace Mono;

internal interface ISystemCertificateProvider
{

	public X509CertificateImpl Import(byte[] data, CertificateImportFlags importFlags = null) { }

	public X509CertificateImpl Import(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags, CertificateImportFlags importFlags = null) { }

	public X509CertificateImpl Import(X509Certificate cert, CertificateImportFlags importFlags = null) { }

}

