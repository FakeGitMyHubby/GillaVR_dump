namespace Fusion;

public delegate NetworkObjectSpawnDelegate
{

	public NetworkObjectSpawnDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(NetworkSpawnOp result, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(NetworkSpawnOp result) { }

}

