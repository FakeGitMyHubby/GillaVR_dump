namespace Mono.Security.Interface;

public enum AlertDescription : byte
{
	CloseNotify = null,
	UnexpectedMessage = null,
	BadRecordMAC = null,
	DecryptionFailed_RESERVED = null,
	RecordOverflow = null,
	DecompressionFailure = null,
	HandshakeFailure = null,
	NoCertificate_RESERVED = null,
	BadCertificate = null,
	UnsupportedCertificate = null,
	CertificateRevoked = null,
	CertificateExpired = null,
	CertificateUnknown = null,
	IlegalParameter = null,
	UnknownCA = null,
	AccessDenied = null,
	DecodeError = null,
	DecryptError = null,
	ExportRestriction = null,
	ProtocolVersion = null,
	InsuficientSecurity = null,
	InternalError = null,
	UserCancelled = null,
	NoRenegotiation = null,
	UnsupportedExtension = null,
}

