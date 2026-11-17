namespace System.Security.Cryptography;

internal enum AsnDecodeStatus : int
{
	NotDecoded = null,
	Ok = null,
	BadAsn = null,
	BadTag = null,
	BadLength = null,
	InformationNotAvailable = null,
}

