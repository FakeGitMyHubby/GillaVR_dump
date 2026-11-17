namespace System.Net;

public delegate DownloadProgressChangedEventHandler
{

	public DownloadProgressChangedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, DownloadProgressChangedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, DownloadProgressChangedEventArgs e) { }

}

