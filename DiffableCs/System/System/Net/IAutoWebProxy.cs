namespace System.Net;

internal interface IAutoWebProxy : IEquatable<T>
{

	public ProxyChain GetProxies(Uri destination) { }

}

