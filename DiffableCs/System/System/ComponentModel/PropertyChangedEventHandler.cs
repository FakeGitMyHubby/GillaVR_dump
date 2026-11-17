namespace System.ComponentModel;

public delegate PropertyChangedEventHandler
{

	public PropertyChangedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, PropertyChangedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, PropertyChangedEventArgs e) { }

}

