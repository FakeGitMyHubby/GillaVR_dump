namespace System.Net.Security;

public delegate RemoteCertificateValidationCallback
{

	public RemoteCertificateValidationCallback(object object, nint method) { }

	public virtual bool Invoke(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

}

