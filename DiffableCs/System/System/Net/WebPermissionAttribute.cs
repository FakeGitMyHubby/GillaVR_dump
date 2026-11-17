namespace System.Net;

[AttributeUsage(109, AllowMultiple = True, Inherited = False)]
public sealed class WebPermissionAttribute : CodeAccessSecurityAttribute
{
	private object m_accept; //Field offset: 0x18
	private object m_connect; //Field offset: 0x20

	public string Accept
	{
		 get { } //Length: 44
		 set { } //Length: 240
	}

	public string AcceptPattern
	{
		 get { } //Length: 196
		 set { } //Length: 428
	}

	public string Connect
	{
		 get { } //Length: 44
		 set { } //Length: 240
	}

	public string ConnectPattern
	{
		 get { } //Length: 196
		 set { } //Length: 428
	}

	public WebPermissionAttribute(SecurityAction action) { }

	public override IPermission CreatePermission() { }

	public string get_Accept() { }

	public string get_AcceptPattern() { }

	public string get_Connect() { }

	public string get_ConnectPattern() { }

	public void set_Accept(string value) { }

	public void set_AcceptPattern(string value) { }

	public void set_Connect(string value) { }

	public void set_ConnectPattern(string value) { }

}

