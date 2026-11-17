namespace Mono.Security.Interface;

[Flags]
public enum TlsProtocols : int
{
	Zero = null,
	Tls10Client = null,
	Tls10Server = null,
	Tls10 = null,
	Tls11Client = null,
	Tls11Server = null,
	Tls11 = null,
	Tls12Client = null,
	Tls12Server = null,
	Tls12 = null,
	ClientMask = null,
	ServerMask = null,
}

