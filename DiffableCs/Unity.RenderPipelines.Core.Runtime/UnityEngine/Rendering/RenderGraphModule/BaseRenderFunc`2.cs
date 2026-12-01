namespace UnityEngine.Rendering.RenderGraphModule;

public delegate BaseRenderFunc`2
{

	public BaseRenderFunc`2(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(PassData data, PassData renderGraphContext, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(PassData data, PassData renderGraphContext) { }

}

