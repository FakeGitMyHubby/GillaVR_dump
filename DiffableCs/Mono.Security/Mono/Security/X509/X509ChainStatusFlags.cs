namespace Mono.Security.X509;

[Flags]
public enum X509ChainStatusFlags : int
{
	InvalidBasicConstraints = null,
	NoError = null,
	NotSignatureValid = null,
	NotTimeNested = null,
	NotTimeValid = null,
	PartialChain = null,
	UntrustedRoot = null,
}

