namespace System.ComponentModel;

public delegate RefreshEventHandler
{

	public RefreshEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(RefreshEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(RefreshEventArgs e) { }

}

