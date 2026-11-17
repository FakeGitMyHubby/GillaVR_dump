namespace Newtonsoft.Json.Serialization;

public delegate ExtensionDataGetter
{

	public ExtensionDataGetter(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object o, AsyncCallback callback, object object) { }

	public virtual IEnumerable<KeyValuePair<object, object>> EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public virtual IEnumerable<KeyValuePair<object, object>> Invoke(object o) { }

}

