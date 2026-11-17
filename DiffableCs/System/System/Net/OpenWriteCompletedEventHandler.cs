namespace System.Net;

public delegate OpenWriteCompletedEventHandler
{

	public OpenWriteCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, OpenWriteCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, OpenWriteCompletedEventArgs e) { }

}

