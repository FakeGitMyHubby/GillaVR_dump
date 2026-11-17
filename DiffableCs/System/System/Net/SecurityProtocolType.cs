namespace System.Net;

[Flags]
public enum SecurityProtocolType : int
{
	SystemDefault = null,
	Ssl3 = null,
	Tls = null,
	Tls11 = null,
	Tls12 = null,
	Tls13 = null,
}

