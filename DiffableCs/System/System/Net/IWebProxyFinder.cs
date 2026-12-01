namespace System.Net;

internal interface IWebProxyFinder : IEquatable<T>
{

	public bool IsValid
	{
		 get { } //Length: 0
	}

	public void Abort() { }

	public bool get_IsValid() { }

	public bool GetProxies(Uri destination, out IList<string> proxyList) { }

	public void Reset() { }

}

