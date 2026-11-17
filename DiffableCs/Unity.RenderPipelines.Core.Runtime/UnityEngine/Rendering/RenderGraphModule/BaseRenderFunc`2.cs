namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public delegate BaseRenderFunc`2
{

	public BaseRenderFunc`2(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(PassData data, ContextType renderGraphContext, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(PassData data, ContextType renderGraphContext) { }

}

