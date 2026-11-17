namespace Fusion;

public delegate FusionGlobalScriptableObjectUnloadDelegate
{

	public FusionGlobalScriptableObjectUnloadDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(FusionGlobalScriptableObject instance, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(FusionGlobalScriptableObject instance) { }

}

