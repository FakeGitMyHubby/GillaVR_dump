namespace UnityEngine.Rendering.Universal.Internal;

public class DepthNormalOnlyPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__3_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal bool enableRenderingLayers; //Field offset: 0x10
		internal MaskSize maskSize; //Field offset: 0x14
		internal RendererListHandle rendererList; //Field offset: 0x18

		public PassData() { }

	}

	private static readonly List<ShaderTagId> k_DepthNormals; //Field offset: 0x0
	private static readonly List<ShaderTagId> k_DepthNormalsOnly; //Field offset: 0x8
	internal static readonly string k_CameraNormalsTextureName; //Field offset: 0x10
	private static readonly int s_CameraDepthTextureID; //Field offset: 0x18
	private static readonly int s_CameraNormalsTextureID; //Field offset: 0x1C
	private static readonly int s_CameraRenderingLayersTextureID; //Field offset: 0x20
	[CompilerGenerated]
	private List<ShaderTagId> <shaderTagIds>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <enableRenderingLayers>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private MaskSize <renderingLayersMaskSize>k__BackingField; //Field offset: 0x6C
	private FilteringSettings m_FilteringSettings; //Field offset: 0x70

	internal bool enableRenderingLayers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal MaskSize renderingLayersMaskSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal List<ShaderTagId> shaderTagIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static DepthNormalOnlyPass() { }

	public DepthNormalOnlyPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RendererList rendererList) { }

	[CompilerGenerated]
	internal bool get_enableRenderingLayers() { }

	[CompilerGenerated]
	internal MaskSize get_renderingLayersMaskSize() { }

	[CompilerGenerated]
	internal List<ShaderTagId> get_shaderTagIds() { }

	public static GraphicsFormat GetGraphicsFormat() { }

	private RendererListParams InitRendererListParams(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	public override void OnCameraCleanup(CommandBuffer cmd) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle cameraNormalsTexture, in TextureHandle depthTexture, in TextureHandle renderingLayersTexture, uint batchLayerMask, bool setGlobalDepth, bool setGlobalNormalAndRenderingLayers, bool allowPartialPass) { }

	[CompilerGenerated]
	internal void set_enableRenderingLayers(bool value) { }

	[CompilerGenerated]
	internal void set_renderingLayersMaskSize(MaskSize value) { }

	[CompilerGenerated]
	internal void set_shaderTagIds(List<ShaderTagId> value) { }

	public void Setup(RTHandle depthHandle, RTHandle normalHandle) { }

	public void Setup(RTHandle depthHandle, RTHandle normalHandle, RTHandle decalLayerHandle) { }

}

