namespace Fusion;

public delegate NetworkRunnerRpcEventDelegate
{

	public NetworkRunnerRpcEventDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(NetworkRunnerDebugRpcEvent e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(NetworkRunnerDebugRpcEvent e) { }

}

