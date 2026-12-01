namespace UnityEngine.Rendering.RenderGraphModule;

internal class RenderGraphValidationLayer : T, IEquatable<VolumeParameter<TonemappingMode>>, T, IEquatable<VolumeParameter<Vector2>>
{
	private class RenderGraphResourcesData
	{
		public DynamicArray<IRenderGraphResource> resourceArray; //Field offset: 0x10
		public int sharedResourcesCount; //Field offset: 0x18
		public IRenderGraphResourcePool pool; //Field offset: 0x20
		public ResourceCreateCallback createResourceCallback; //Field offset: 0x28
		public ResourceCallback releaseResourceCallback; //Field offset: 0x30

		public RenderGraphResourcesData() { }

		public int AddNewRenderGraphResource(out Type outRes, bool pooledResource = null) { }

		public void Cleanup() { }

		public void Clear(bool onException, int frameIndex) { }

		public void PurgeUnusedGraphicsResources(int frameIndex) { }

	}


	public RenderGraphValidationLayer() { }

	public void AllowGlobalStateModification(bool value) { }

	public void AllowPassCulling(bool value) { }

	public virtual void Clear() { }

	public BufferHandle CreateTransientBuffer(in BufferHandle computebuffer) { }

	public BufferHandle CreateTransientBuffer(in BufferDesc desc) { }

	public TextureHandle CreateTransientTexture(in TextureHandle texture) { }

	public TextureHandle CreateTransientTexture(in TextureDesc desc) { }

	public virtual void Dispose() { }

	public void EnableAsyncCompute(bool value) { }

	public void EnableFoveatedRasterization(bool value) { }

	public void GenerateDebugData(bool value) { }

	public virtual void OnPassAddedBegin(in RenderPassInfo renderPassInfo) { }

	public virtual void OnPassAddedDispose() { }

	public void SetExtendedFeatureFlags(ExtendedFeatureFlags extendedFeatureFlags) { }

	public virtual void SetGlobalTextureAfterPass(in TextureHandle input, int propertyId) { }

	public virtual void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	public TextureHandle SetRandomAccessAttachment(TextureHandle tex, int index, AccessFlags flags) { }

	public virtual void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	public virtual void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags, int mipLevel, int depthSlice) { }

	public void SetRenderFunc(BaseRenderFunc<DescType, RasterGraphContext> renderFunc) { }

	public void SetShadingRateCombiner(ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	public void SetShadingRateFragmentSize(ShadingRateFragmentSize shadingRateFragmentSize) { }

	public void SetShadingRateImageAttachment(in TextureHandle tex) { }

	private BufferHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientBuffer(in BufferHandle computebuffer) { }

	private BufferHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientBuffer(in BufferDesc desc) { }

	private TextureHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientTexture(in TextureDesc desc) { }

	private TextureHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientTexture(in TextureHandle texture) { }

	private void UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.UseRendererList(in RendererListHandle input) { }

	private void UnityEngine.Rendering.RenderGraphModule.IRasterRenderGraphBuilder.SetShadingRateImageAttachment(in TextureHandle tex) { }

	public virtual void UseAllGlobalTextures(bool enable) { }

	public virtual BufferHandle UseBuffer(in BufferHandle input, AccessFlags flags) { }

	public BufferHandle UseBufferRandomAccess(BufferHandle tex, int index, AccessFlags flags = null) { }

	public BufferHandle UseBufferRandomAccess(BufferHandle tex, int index, bool preserveCounterValue, AccessFlags flags) { }

	public virtual void UseGlobalTexture(int propertyId, AccessFlags flags) { }

	public void UseRendererList(in RendererListHandle input) { }

	public virtual void UseTexture(in TextureHandle input, AccessFlags flags) { }

}

