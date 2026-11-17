namespace Mono.Security.Interface;

public delegate MonoLocalCertificateSelectionCallback
{

	public MonoLocalCertificateSelectionCallback(object object, nint method) { }

	public virtual X509Certificate Invoke(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers) { }

}

