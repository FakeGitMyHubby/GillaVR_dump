namespace Newtonsoft.Json.Utilities;

internal delegate MethodCall`2
{

	public MethodCall`2(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(T target, object[] args, AsyncCallback callback, object object) { }

	public virtual T EndInvoke(IAsyncResult result) { }

	public virtual T Invoke(T target, object[] args) { }

}

