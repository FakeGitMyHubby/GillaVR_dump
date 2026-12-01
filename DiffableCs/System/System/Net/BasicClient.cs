namespace System.Net;

internal class BasicClient : IEquatable<T>
{

	public string AuthenticationType
	{
		 get { } //Length: 64
	}

	public bool CanPreAuthenticate
	{
		 get { } //Length: 8
	}

	public BasicClient() { }

	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	public string get_AuthenticationType() { }

	public bool get_CanPreAuthenticate() { }

	private static byte[] GetBytes(string str) { }

	private static Authorization InternalAuthenticate(WebRequest webRequest, ICredentials credentials) { }

	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

