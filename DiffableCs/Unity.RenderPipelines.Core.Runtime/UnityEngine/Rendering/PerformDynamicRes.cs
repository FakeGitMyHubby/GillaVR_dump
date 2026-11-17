namespace UnityEngine.Rendering;

public delegate PerformDynamicRes
{

	public PerformDynamicRes(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	public virtual float EndInvoke(IAsyncResult result) { }

	public virtual float Invoke() { }

}

