namespace System.Net.Security;

public delegate LocalCertificateSelectionCallback
{

	public LocalCertificateSelectionCallback(object object, nint method) { }

	public virtual X509Certificate Invoke(object sender, string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers) { }

}

