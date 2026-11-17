namespace Fusion;

public delegate RpcInvokeDelegate
{

	public RpcInvokeDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(in RpcInvokeContext context, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(in RpcInvokeContext context, IAsyncResult result) { }

	public virtual void Invoke(in RpcInvokeContext context) { }

}

