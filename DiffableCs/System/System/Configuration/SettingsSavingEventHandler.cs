namespace System.Configuration;

public delegate SettingsSavingEventHandler
{

	public SettingsSavingEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, CancelEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, CancelEventArgs e) { }

}

