namespace Fusion;

public delegate NetworkRunnerDebugEventDelegate
{

	public NetworkRunnerDebugEventDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(in NetworkRunnerDebugEvent e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(in NetworkRunnerDebugEvent e, IAsyncResult result) { }

	public virtual void Invoke(in NetworkRunnerDebugEvent e) { }

}

