namespace System.ComponentModel;

public delegate ListChangedEventHandler
{

	public ListChangedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, ListChangedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, ListChangedEventArgs e) { }

}

