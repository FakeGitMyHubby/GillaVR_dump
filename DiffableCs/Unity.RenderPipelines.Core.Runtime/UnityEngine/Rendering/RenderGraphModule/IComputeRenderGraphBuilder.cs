namespace UnityEngine.Rendering.RenderGraphModule;

public interface IComputeRenderGraphBuilder : T, IEquatable<VolumeParameter<Color>>
{

	public void SetRenderFunc(BaseRenderFunc<TSession, ComputeGraphContext> renderFunc) { }

}

