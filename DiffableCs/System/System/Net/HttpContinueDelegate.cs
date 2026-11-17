namespace System.Net;

public delegate HttpContinueDelegate
{

	public HttpContinueDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(int StatusCode, WebHeaderCollection httpHeaders, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(int StatusCode, WebHeaderCollection httpHeaders) { }

}

