namespace UnityEngine.Rendering;

internal delegate OnCullingCompleteCallback
{

	public OnCullingCompleteCallback(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(JobHandle jobHandle, in BatchCullingContext cullingContext, in BatchCullingOutput cullingOutput, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(in BatchCullingContext cullingContext, in BatchCullingOutput cullingOutput, IAsyncResult result) { }

	public virtual void Invoke(JobHandle jobHandle, in BatchCullingContext cullingContext, in BatchCullingOutput cullingOutput) { }

}

