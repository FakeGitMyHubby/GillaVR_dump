namespace System.Security.Cryptography.X509Certificates;

[Flags]
public enum X509VerificationFlags : int
{
	NoFlag = null,
	IgnoreNotTimeValid = null,
	IgnoreCtlNotTimeValid = null,
	IgnoreNotTimeNested = null,
	IgnoreInvalidBasicConstraints = null,
	AllowUnknownCertificateAuthority = null,
	IgnoreWrongUsage = null,
	IgnoreInvalidName = null,
	IgnoreInvalidPolicy = null,
	IgnoreEndRevocationUnknown = null,
	IgnoreCtlSignerRevocationUnknown = null,
	IgnoreCertificateAuthorityRevocationUnknown = null,
	IgnoreRootRevocationUnknown = null,
	AllFlags = null,
}

