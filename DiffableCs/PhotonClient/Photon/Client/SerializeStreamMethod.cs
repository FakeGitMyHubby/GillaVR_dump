namespace Photon.Client;

public delegate SerializeStreamMethod
{

	public SerializeStreamMethod(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(StreamBuffer outStream, object customObject, AsyncCallback callback, object object) { }

	public virtual short EndInvoke(IAsyncResult result) { }

	public virtual short Invoke(StreamBuffer outStream, object customObject) { }

}

