namespace Mono.Security.Protocol.Ntlm;

[Flags]
public enum NtlmFlags : int
{
	NegotiateUnicode = null,
	NegotiateOem = null,
	RequestTarget = null,
	NegotiateNtlm = null,
	NegotiateDomainSupplied = null,
	NegotiateWorkstationSupplied = null,
	NegotiateAlwaysSign = null,
	NegotiateNtlm2Key = null,
	Negotiate128 = null,
	Negotiate56 = null,
}

