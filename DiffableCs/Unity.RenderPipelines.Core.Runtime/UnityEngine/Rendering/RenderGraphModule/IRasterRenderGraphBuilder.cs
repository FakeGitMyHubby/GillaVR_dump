namespace UnityEngine.Rendering.RenderGraphModule;

public interface IRasterRenderGraphBuilder : IEquatable<VolumeParameter<DepthOfFieldMode>>, T, IEquatable<VolumeParameter<FilmGrainLookup>>
{

	public void SetExtendedFeatureFlags(ExtendedFeatureFlags extendedFeatureFlags) { }

	public void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags = null) { }

	public void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	public void SetRenderFunc(BaseRenderFunc<PassData, RasterGraphContext> renderFunc) { }

	public void SetShadingRateCombiner(ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	public void SetShadingRateFragmentSize(ShadingRateFragmentSize shadingRateFragmentSize) { }

	public void SetShadingRateImageAttachment(in TextureHandle tex) { }

}

