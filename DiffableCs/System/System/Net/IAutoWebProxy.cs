namespace System.Net;

internal interface IAutoWebProxy : T
{

	public ProxyChain GetProxies(Uri destination) { }

}

