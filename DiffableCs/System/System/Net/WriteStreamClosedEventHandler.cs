namespace System.Net;

[EditorBrowsable(1)]
public delegate WriteStreamClosedEventHandler
{

	public WriteStreamClosedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, WriteStreamClosedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, WriteStreamClosedEventArgs e) { }

}

