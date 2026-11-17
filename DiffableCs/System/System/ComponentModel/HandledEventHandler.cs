namespace System.ComponentModel;

public delegate HandledEventHandler
{

	public HandledEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, HandledEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, HandledEventArgs e) { }

}

