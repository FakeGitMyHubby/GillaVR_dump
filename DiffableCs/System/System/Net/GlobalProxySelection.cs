namespace System.Net;

[Obsolete("This class has been deprecated. Please use WebRequest.DefaultWebProxy instead to access and set the global default proxy. Use 'null' instead of GetEmptyWebProxy. https://go.microsoft.com/fwlink/?linkid=14202")]
public class GlobalProxySelection
{

	public static IWebProxy Select
	{
		 get { } //Length: 164
		 set { } //Length: 84
	}

	public GlobalProxySelection() { }

	public static IWebProxy get_Select() { }

	public static IWebProxy GetEmptyWebProxy() { }

	public static void set_Select(IWebProxy value) { }

}

