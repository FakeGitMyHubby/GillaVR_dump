namespace System.Security.Cryptography.X509Certificates;

[Flags]
public enum X509ChainStatusFlags : int
{
	NoError = null,
	NotTimeValid = null,
	NotTimeNested = null,
	Revoked = null,
	NotSignatureValid = null,
	NotValidForUsage = null,
	UntrustedRoot = null,
	RevocationStatusUnknown = null,
	Cyclic = null,
	InvalidExtension = null,
	InvalidPolicyConstraints = null,
	InvalidBasicConstraints = null,
	InvalidNameConstraints = null,
	HasNotSupportedNameConstraint = null,
	HasNotDefinedNameConstraint = null,
	HasNotPermittedNameConstraint = null,
	HasExcludedNameConstraint = null,
	PartialChain = null,
	CtlNotTimeValid = null,
	CtlNotSignatureValid = null,
	CtlNotValidForUsage = null,
	OfflineRevocation = null,
	NoIssuanceChainPolicy = null,
	ExplicitDistrust = null,
	HasNotSupportedCriticalExtension = null,
	HasWeakSignature = null,
}

