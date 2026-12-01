namespace UnityEngine.Rendering.RenderGraphModule;

public interface IUnsafeRenderGraphBuilder : T, IEquatable<VolumeParameter<Cubemap>>, T
{

	public void SetRenderFunc(BaseRenderFunc<PassData, UnsafeGraphContext> renderFunc) { }

}

