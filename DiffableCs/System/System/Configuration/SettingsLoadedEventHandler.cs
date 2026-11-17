namespace System.Configuration;

public delegate SettingsLoadedEventHandler
{

	public SettingsLoadedEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, SettingsLoadedEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, SettingsLoadedEventArgs e) { }

}

