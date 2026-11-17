namespace Mono.Security.Interface;

public delegate MonoRemoteCertificateValidationCallback
{

	public MonoRemoteCertificateValidationCallback(object object, nint method) { }

	public virtual bool Invoke(string targetHost, X509Certificate certificate, X509Chain chain, MonoSslPolicyErrors sslPolicyErrors) { }

}

