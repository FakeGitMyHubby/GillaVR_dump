namespace System.ComponentModel;

public delegate CollectionChangeEventHandler
{

	public CollectionChangeEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, CollectionChangeEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, CollectionChangeEventArgs e) { }

}

