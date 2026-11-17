namespace System.Net;

internal delegate HttpAbortDelegate
{

	public HttpAbortDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(HttpWebRequest request, WebException webException, AsyncCallback callback, object object) { }

	public virtual bool EndInvoke(IAsyncResult result) { }

	public virtual bool Invoke(HttpWebRequest request, WebException webException) { }

}

