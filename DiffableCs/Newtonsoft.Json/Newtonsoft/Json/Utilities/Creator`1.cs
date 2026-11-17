namespace Newtonsoft.Json.Utilities;

internal delegate Creator`1
{

	public Creator`1(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	public virtual T EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public virtual T Invoke() { }

}

