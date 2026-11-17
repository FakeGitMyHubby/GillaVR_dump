namespace System.Configuration;

public delegate SettingChangingEventHandler
{

	public SettingChangingEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, SettingChangingEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, SettingChangingEventArgs e) { }

}

