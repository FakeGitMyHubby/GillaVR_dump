namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public interface IComputeRenderGraphBuilder : T10, T
{

	public void SetRenderFunc(BaseRenderFunc<PassData, ComputeGraphContext> renderFunc) { }

}

