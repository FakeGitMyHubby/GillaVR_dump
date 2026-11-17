namespace System.Net;

public delegate OpenReadCompletedEventHandler
{

	public OpenReadCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, OpenReadCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, OpenReadCompletedEventArgs e) { }

}

