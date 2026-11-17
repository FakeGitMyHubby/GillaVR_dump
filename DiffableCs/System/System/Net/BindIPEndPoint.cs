namespace System.Net;

public delegate BindIPEndPoint
{

	public BindIPEndPoint(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(ServicePoint servicePoint, IPEndPoint remoteEndPoint, int retryCount, AsyncCallback callback, object object) { }

	public virtual IPEndPoint EndInvoke(IAsyncResult result) { }

	public virtual IPEndPoint Invoke(ServicePoint servicePoint, IPEndPoint remoteEndPoint, int retryCount) { }

}

