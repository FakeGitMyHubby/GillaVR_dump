namespace System.Net;

internal class DigestClient : T4
{
	private static readonly Hashtable cache; //Field offset: 0x0

	public string AuthenticationType
	{
		 get { } //Length: 64
	}

	private static Hashtable Cache
	{
		 get { } //Length: 408
	}

	public bool CanPreAuthenticate
	{
		 get { } //Length: 8
	}

	private static DigestClient() { }

	public DigestClient() { }

	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	private static void CheckExpired(int count) { }

	public string get_AuthenticationType() { }

	private static Hashtable get_Cache() { }

	public bool get_CanPreAuthenticate() { }

	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

