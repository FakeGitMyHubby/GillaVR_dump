namespace System.ComponentModel;

public delegate ProgressChangedEventHandler
{

	public ProgressChangedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, ProgressChangedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, ProgressChangedEventArgs e) { }

}

