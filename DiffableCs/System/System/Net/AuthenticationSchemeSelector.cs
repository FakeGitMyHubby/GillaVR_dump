namespace System.Net;

public delegate AuthenticationSchemeSelector
{

	public AuthenticationSchemeSelector(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(HttpListenerRequest httpRequest, AsyncCallback callback, object object) { }

	public virtual AuthenticationSchemes EndInvoke(IAsyncResult result) { }

	public virtual AuthenticationSchemes Invoke(HttpListenerRequest httpRequest) { }

}

