namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public interface IUnsafeRenderGraphBuilder : T9, T, T9
{

	public void SetRenderFunc(BaseRenderFunc<PassData, UnsafeGraphContext> renderFunc) { }

}

