namespace Mono.Security.Interface;

[Flags]
public enum MonoSslPolicyErrors : int
{
	None = null,
	RemoteCertificateNotAvailable = null,
	RemoteCertificateNameMismatch = null,
	RemoteCertificateChainErrors = null,
}

