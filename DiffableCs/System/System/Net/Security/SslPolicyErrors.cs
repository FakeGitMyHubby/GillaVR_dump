namespace System.Net.Security;

[Flags]
public enum SslPolicyErrors : int
{
	None = null,
	RemoteCertificateNotAvailable = null,
	RemoteCertificateNameMismatch = null,
	RemoteCertificateChainErrors = null,
}

