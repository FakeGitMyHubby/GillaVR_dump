namespace System.Net;

internal class NtlmClient : T4
{
	private IAuthenticationModule authObject; //Field offset: 0x10

	public string AuthenticationType
	{
		 get { } //Length: 64
	}

	public bool CanPreAuthenticate
	{
		 get { } //Length: 8
	}

	public NtlmClient() { }

	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	public string get_AuthenticationType() { }

	public bool get_CanPreAuthenticate() { }

	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

