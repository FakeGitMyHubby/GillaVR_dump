namespace System.Net;

public delegate UploadValuesCompletedEventHandler
{

	public UploadValuesCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, UploadValuesCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, UploadValuesCompletedEventArgs e) { }

}

