namespace System.Security.Cryptography.X509Certificates;

[Flags]
public enum X509KeyUsageFlags : int
{
	None = null,
	EncipherOnly = null,
	CrlSign = null,
	KeyCertSign = null,
	KeyAgreement = null,
	DataEncipherment = null,
	KeyEncipherment = null,
	NonRepudiation = null,
	DigitalSignature = null,
	DecipherOnly = null,
}

