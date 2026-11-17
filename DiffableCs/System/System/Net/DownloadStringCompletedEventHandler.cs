namespace System.Net;

public delegate DownloadStringCompletedEventHandler
{

	public DownloadStringCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, DownloadStringCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, DownloadStringCompletedEventArgs e) { }

}

