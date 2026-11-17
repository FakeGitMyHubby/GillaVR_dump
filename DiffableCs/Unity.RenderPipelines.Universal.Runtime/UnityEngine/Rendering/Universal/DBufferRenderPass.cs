namespace UnityEngine.Rendering.Universal;

internal class DBufferRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<DebugFinalValidationPassData, RasterGraphContext> <>9__103_0; //Field offset: 0x8
		public static BaseRenderFunc<DebugSetupPassData, RasterGraphContext> <>9__108_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Setup>b__108_0(DebugSetupPassData data, RasterGraphContext context) { }

		internal void <UpdateShaderGlobalPropertiesForFinalValidationPass>b__103_0(DebugFinalValidationPassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal DecalDrawDBufferSystem drawSystem; //Field offset: 0x10
		internal DBufferSettings settings; //Field offset: 0x18
		internal bool decalLayers; //Field offset: 0x20
		internal RTHandle dBufferDepth; //Field offset: 0x28
		internal RTHandle[] dBufferColorHandles; //Field offset: 0x30
		internal RendererListHandle rendererList; //Field offset: 0x38

		public PassData() { }

	}

	internal static string[] s_DBufferNames; //Field offset: 0x0
	internal static string s_DBufferDepthName; //Field offset: 0x8
	private static readonly int s_SSAOTextureID; //Field offset: 0x10
	private DecalDrawDBufferSystem m_DrawSystem; //Field offset: 0x60
	private DBufferSettings m_Settings; //Field offset: 0x68
	private FilteringSettings m_FilteringSettings; //Field offset: 0x70
	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0x90
	private bool m_DecalLayers; //Field offset: 0x98
	private TextureHandle[] dbufferHandles; //Field offset: 0xA0

	private static DBufferRenderPass() { }

	public DBufferRenderPass(Material dBufferClear, DBufferSettings settings, DecalDrawDBufferSystem drawSystem, bool decalLayers) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RendererList rendererList, bool renderGraph) { }

	private void InitPassData(ref PassData passData) { }

	private RendererListParams InitRendererListParams(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	public override void OnCameraCleanup(CommandBuffer cmd) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	private static void SetKeywords(RasterCommandBuffer cmd, PassData passData) { }

}

