namespace System.Net;

public delegate UploadDataCompletedEventHandler
{

	public UploadDataCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, UploadDataCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, UploadDataCompletedEventArgs e) { }

}

