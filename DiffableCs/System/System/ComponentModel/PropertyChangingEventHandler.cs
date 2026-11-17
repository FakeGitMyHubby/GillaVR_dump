namespace System.ComponentModel;

public delegate PropertyChangingEventHandler
{

	public PropertyChangingEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, PropertyChangingEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, PropertyChangingEventArgs e) { }

}

