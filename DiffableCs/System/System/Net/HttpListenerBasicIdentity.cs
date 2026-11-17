namespace System.Net;

public class HttpListenerBasicIdentity : GenericIdentity
{
	private string password; //Field offset: 0x88

	public virtual string Password
	{
		 get { } //Length: 8
	}

	public HttpListenerBasicIdentity(string username, string password) { }

	public virtual string get_Password() { }

}

