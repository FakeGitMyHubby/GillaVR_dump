namespace System.ComponentModel;

public delegate DoWorkEventHandler
{

	public DoWorkEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, DoWorkEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, DoWorkEventArgs e) { }

}

