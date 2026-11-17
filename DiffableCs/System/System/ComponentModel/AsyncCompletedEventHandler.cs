namespace System.ComponentModel;

public delegate AsyncCompletedEventHandler
{

	public AsyncCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, AsyncCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, AsyncCompletedEventArgs e) { }

}

