namespace UnityEngine.Rendering.Universal.Internal;

public class DrawObjectsPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__12_0(PassData data, RasterGraphContext context) { }

	}

	internal class PassData
	{
		internal TextureHandle albedoHdl; //Field offset: 0x10
		internal TextureHandle depthHdl; //Field offset: 0x20
		internal TextureHandle screenSpaceIrradianceHdl; //Field offset: 0x30
		internal UniversalCameraData cameraData; //Field offset: 0x40
		internal bool isOpaque; //Field offset: 0x48
		internal bool shouldTransparentsReceiveShadows; //Field offset: 0x49
		internal uint batchLayerMask; //Field offset: 0x4C
		internal bool isActiveTargetBackBuffer; //Field offset: 0x50
		internal RendererListHandle rendererListHdl; //Field offset: 0x54
		internal RendererListHandle objectsWithErrorRendererListHdl; //Field offset: 0x60
		internal DebugRendererLists debugRendererLists; //Field offset: 0x70
		internal RendererList rendererList; //Field offset: 0x78
		internal RendererList objectsWithErrorRendererList; //Field offset: 0x90

		public PassData() { }

	}

	private static readonly int s_DrawObjectPassDataPropID; //Field offset: 0x0
	private FilteringSettings m_FilteringSettings; //Field offset: 0x5C
	private RenderStateBlock m_RenderStateBlock; //Field offset: 0x7C
	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0xE8
	private bool m_IsOpaque; //Field offset: 0xF0
	public bool m_ShouldTransparentsReceiveShadows; //Field offset: 0xF1

	private static DrawObjectsPass() { }

	public DrawObjectsPass(string profilerTag, ShaderTagId[] shaderTagIds, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	public DrawObjectsPass(string profilerTag, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	internal DrawObjectsPass(URPProfileId profileId, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	internal static bool CanDisableZWrite(UniversalCameraData cameraData, bool isOpaque) { }

	internal static void ExecutePass(RasterCommandBuffer cmd, PassData data, RendererList rendererList, RendererList objectsWithErrorRendererList, bool yFlip) { }

	internal void Init(bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference, ShaderTagId[] shaderTagIds = null) { }

	internal void InitPassData(UniversalCameraData cameraData, ref PassData passData, uint batchLayerMask, bool isActiveTargetBackBuffer = null) { }

	internal void InitRendererLists(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, ref PassData passData, RenderGraph renderGraph, bool zWriteOff) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle colorTarget, in TextureHandle depthTarget, in TextureHandle mainShadowsTexture, in TextureHandle additionalShadowsTexture, uint batchLayerMask = null, bool isMainOpaquePass = null) { }

}

