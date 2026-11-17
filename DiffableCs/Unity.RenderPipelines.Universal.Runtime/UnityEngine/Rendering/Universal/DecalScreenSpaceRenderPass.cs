namespace UnityEngine.Rendering.Universal;

internal class DecalScreenSpaceRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__11_0(PassData data, RasterGraphContext rgContext) { }

	}

	private class PassData
	{
		internal DecalDrawScreenSpaceSystem drawSystem; //Field offset: 0x10
		internal DecalScreenSpaceSettings settings; //Field offset: 0x18
		internal bool decalLayers; //Field offset: 0x20
		internal bool isGLDevice; //Field offset: 0x21
		internal TextureHandle colorTarget; //Field offset: 0x24
		internal UniversalCameraData cameraData; //Field offset: 0x38
		internal RendererListHandle rendererList; //Field offset: 0x40

		public PassData() { }

	}

	private FilteringSettings m_FilteringSettings; //Field offset: 0x5C
	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0x80
	private DecalDrawScreenSpaceSystem m_DrawSystem; //Field offset: 0x88
	private DecalScreenSpaceSettings m_Settings; //Field offset: 0x90
	private bool m_DecalLayers; //Field offset: 0x98

	public DecalScreenSpaceRenderPass(DecalScreenSpaceSettings settings, DecalDrawScreenSpaceSystem drawSystem, bool decalLayers) { }

	private RendererListParams CreateRenderListParams(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RendererList rendererList) { }

	private void InitPassData(UniversalCameraData cameraData, ref PassData passData) { }

	public override void OnCameraCleanup(CommandBuffer cmd) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

