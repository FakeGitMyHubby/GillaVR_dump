namespace System.Net;

public delegate UploadProgressChangedEventHandler
{

	public UploadProgressChangedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, UploadProgressChangedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, UploadProgressChangedEventArgs e) { }

}

