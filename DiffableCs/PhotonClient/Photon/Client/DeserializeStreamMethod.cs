namespace Photon.Client;

public delegate DeserializeStreamMethod
{

	public DeserializeStreamMethod(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(StreamBuffer inStream, short length, AsyncCallback callback, object object) { }

	public virtual object EndInvoke(IAsyncResult result) { }

	public virtual object Invoke(StreamBuffer inStream, short length) { }

}

