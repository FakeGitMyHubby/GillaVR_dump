namespace System.Net;

internal class StaticProxy : ProxyChain
{
	private Uri m_Proxy; //Field offset: 0x38

	internal StaticProxy(Uri destination, Uri proxy) { }

	protected override bool GetNextProxy(out Uri proxy) { }

}

