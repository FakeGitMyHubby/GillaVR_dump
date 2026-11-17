namespace System.Net;

public delegate DownloadDataCompletedEventHandler
{

	public DownloadDataCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, DownloadDataCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, DownloadDataCompletedEventArgs e) { }

}

