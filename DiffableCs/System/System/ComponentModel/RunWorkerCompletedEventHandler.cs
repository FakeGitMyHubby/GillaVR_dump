namespace System.ComponentModel;

public delegate RunWorkerCompletedEventHandler
{

	public RunWorkerCompletedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, RunWorkerCompletedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, RunWorkerCompletedEventArgs e) { }

}

