namespace System.ComponentModel;

public delegate AddingNewEventHandler
{

	public AddingNewEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, AddingNewEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, AddingNewEventArgs e) { }

}

