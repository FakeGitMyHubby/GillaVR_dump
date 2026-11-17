namespace UnityEngine.Rendering.RenderGraphModule;

internal class RenderGraphBuilders : T7, T, T7, T, T9, T
{
	private RenderGraphPass m_RenderPass; //Field offset: 0x10
	private RenderGraphResourceRegistry m_Resources; //Field offset: 0x18
	private RenderGraph m_RenderGraph; //Field offset: 0x20
	private RenderGraphValidationLayer m_AdditionalValidationLayer; //Field offset: 0x28
	private bool m_Disposed; //Field offset: 0x30

	internal RenderGraphValidationLayer additionalValidationLayer
	{
		 get { } //Length: 8
	}

	public RenderGraphBuilders() { }

	public void AllowGlobalStateModification(bool value) { }

	public void AllowPassCulling(bool value) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckFrameBufferFetchEmulationIsSupported(in TextureHandle tex) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUseFragment(in TextureHandle tex) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckResource(in ResourceHandle res, bool checkTransientReadWrite = null) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckTextureUVOriginIsValid(in ResourceHandle handle, TextureResource texRes) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckUseFragment(in TextureHandle tex, bool isDepth) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckWriteTo(in ResourceHandle handle) { }

	public BufferHandle CreateTransientBuffer(in BufferHandle computebuffer) { }

	public BufferHandle CreateTransientBuffer(in BufferDesc desc) { }

	public TextureHandle CreateTransientTexture(in TextureDesc desc) { }

	public TextureHandle CreateTransientTexture(in TextureHandle texture) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public void EnableAsyncCompute(bool value) { }

	public void EnableFoveatedRasterization(bool value) { }

	public void GenerateDebugData(bool value) { }

	internal RenderGraphValidationLayer get_additionalValidationLayer() { }

	public void SetExtendedFeatureFlags(ExtendedFeatureFlags extendedFeatureFlags) { }

	public void SetGlobalTextureAfterPass(in TextureHandle input, int propertyId) { }

	public void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	public TextureHandle SetRandomAccessAttachment(TextureHandle input, int index, AccessFlags flags = null) { }

	public void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	public void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags, int mipLevel, int depthSlice) { }

	public void SetRenderFunc(BaseRenderFunc<PassData, ComputeGraphContext> renderFunc) { }

	public void SetRenderFunc(BaseRenderFunc<PassData, RasterGraphContext> renderFunc) { }

	public void SetRenderFunc(BaseRenderFunc<PassData, UnsafeGraphContext> renderFunc) { }

	public void SetShadingRateCombiner(ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	public void SetShadingRateFragmentSize(ShadingRateFragmentSize shadingRateFragmentSize) { }

	public void SetShadingRateImageAttachment(in TextureHandle tex) { }

	public void Setup(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph, RenderGraphValidationLayer validationLayer) { }

	private BufferHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientBuffer(in BufferHandle computebuffer) { }

	private BufferHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientBuffer(in BufferDesc desc) { }

	private TextureHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientTexture(in TextureHandle texture) { }

	private TextureHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientTexture(in TextureDesc desc) { }

	private void UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.SetGlobalTextureAfterPass(in TextureHandle input, int propertyId) { }

	private BufferHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.UseBuffer(in BufferHandle input, AccessFlags flags = null) { }

	private void UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.UseRendererList(in RendererListHandle input) { }

	private void UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.UseTexture(in TextureHandle input, AccessFlags flags = null) { }

	private void UnityEngine.Rendering.RenderGraphModule.IRasterRenderGraphBuilder.SetShadingRateImageAttachment(in TextureHandle tex) { }

	public void UseAllGlobalTextures(bool enable) { }

	public BufferHandle UseBuffer(in BufferHandle input, AccessFlags flags) { }

	public BufferHandle UseBufferRandomAccess(BufferHandle input, int index, bool preserveCounterValue, AccessFlags flags = null) { }

	public BufferHandle UseBufferRandomAccess(BufferHandle input, int index, AccessFlags flags = null) { }

	public void UseGlobalTexture(int propertyId, AccessFlags flags) { }

	public void UseRendererList(in RendererListHandle input) { }

	private ResourceHandle UseResource(in ResourceHandle inputHandle, AccessFlags flags) { }

	public void UseTexture(in TextureHandle input, AccessFlags flags) { }

	private ResourceHandle UseTransientResource(in ResourceHandle inputHandle) { }

}

