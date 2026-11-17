namespace System.Net;

public delegate UploadFileCompletedEventHandler
{

	public UploadFileCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, UploadFileCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, UploadFileCompletedEventArgs e) { }

}

