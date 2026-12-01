namespace System.Net;

internal sealed class EmptyWebProxy : IEquatable<T>, T
{
	private ICredentials m_credentials; //Field offset: 0x10

	public ICredentials Credentials
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EmptyWebProxy() { }

	public ICredentials get_Credentials() { }

	public Uri GetProxy(Uri uri) { }

	public bool IsBypassed(Uri uri) { }

	public void set_Credentials(ICredentials value) { }

	private ProxyChain System.Net.IAutoWebProxy.GetProxies(Uri destination) { }

}

