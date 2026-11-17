namespace Mono.Security.X509.Extensions;

[Flags]
public enum KeyUsages : int
{
	digitalSignature = null,
	nonRepudiation = null,
	keyEncipherment = null,
	dataEncipherment = null,
	keyAgreement = null,
	keyCertSign = null,
	cRLSign = null,
	encipherOnly = null,
	decipherOnly = null,
	none = null,
}

