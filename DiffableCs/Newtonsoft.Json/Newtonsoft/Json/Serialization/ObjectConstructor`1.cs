namespace Newtonsoft.Json.Serialization;

public delegate ObjectConstructor`1
{

	public ObjectConstructor`1(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object[] args, AsyncCallback callback, object object) { }

	public virtual object EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public virtual object Invoke(object[] args) { }

}

