namespace Newtonsoft.Json.Serialization;

public delegate ExtensionDataSetter
{

	public ExtensionDataSetter(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object o, string key, object value, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public virtual void Invoke(object o, string key, object value) { }

}

