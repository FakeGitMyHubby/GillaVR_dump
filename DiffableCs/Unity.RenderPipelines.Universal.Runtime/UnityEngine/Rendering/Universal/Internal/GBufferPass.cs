namespace UnityEngine.Rendering.Universal.Internal;

internal class GBufferPass : ScriptableRenderPass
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

	private class PassData
	{
		internal DeferredLights deferredLights; //Field offset: 0x10
		internal RendererListHandle rendererListHdl; //Field offset: 0x18
		internal RendererListHandle objectsWithErrorRendererListHdl; //Field offset: 0x24
		internal TextureHandle screenSpaceIrradianceHdl; //Field offset: 0x30

		public PassData() { }

	}

	private static readonly int s_CameraNormalsTextureID; //Field offset: 0x0
	private static readonly int s_CameraRenderingLayersTextureID; //Field offset: 0x4
	private static readonly ShaderTagId s_ShaderTagLit; //Field offset: 0x8
	private static readonly ShaderTagId s_ShaderTagSimpleLit; //Field offset: 0xC
	private static readonly ShaderTagId s_ShaderTagUnlit; //Field offset: 0x10
	private static readonly ShaderTagId s_ShaderTagComplexLit; //Field offset: 0x14
	private static readonly ShaderTagId s_ShaderTagBakedLit; //Field offset: 0x18
	private static readonly ShaderTagId s_ShaderTagUniversalGBuffer; //Field offset: 0x1C
	private static readonly ShaderTagId s_ShaderTagUniversalMaterialType; //Field offset: 0x20
	private static ShaderTagId[] s_ShaderTagValues; //Field offset: 0x28
	private static RenderStateBlock[] s_RenderStateBlocks; //Field offset: 0x30
	private DeferredLights m_DeferredLights; //Field offset: 0x60
	private FilteringSettings m_FilteringSettings; //Field offset: 0x68
	private RenderStateBlock m_RenderStateBlock; //Field offset: 0x88

	private static GBufferPass() { }

	public GBufferPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference, DeferredLights deferredLights) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData data, RendererList rendererList, RendererList errorRendererList) { }

	private void InitRendererLists(ref PassData passData, ScriptableRenderContext context, RenderGraph renderGraph, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, uint batchLayerMask = null) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, bool setGlobalTextures, uint batchLayerMask = null) { }

}

