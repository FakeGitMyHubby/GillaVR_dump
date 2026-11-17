namespace System.Net;

public delegate UploadStringCompletedEventHandler
{

	public UploadStringCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, UploadStringCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, UploadStringCompletedEventArgs e) { }

}

