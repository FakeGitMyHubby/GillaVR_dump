namespace Mono.Security.Protocol.Ntlm;

public enum NtlmAuthLevel : int
{
	LM_and_NTLM = null,
	LM_and_NTLM_and_try_NTLMv2_Session = null,
	NTLM_only = null,
	NTLMv2_only = null,
}

