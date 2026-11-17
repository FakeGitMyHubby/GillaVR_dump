namespace UnityEngine.Rendering.Universal;

internal class DecalForwardEmissivePass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__15_0(PassData data, RasterGraphContext rgContext) { }

	}

	private class PassData
	{
		internal DecalDrawFowardEmissiveSystem drawSystem; //Field offset: 0x10
		internal RendererListHandle rendererList; //Field offset: 0x18

		public PassData() { }

	}

	private FilteringSettings m_FilteringSettings; //Field offset: 0x5C
	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0x80
	private DecalDrawFowardEmissiveSystem m_DrawSystem; //Field offset: 0x88

	public DecalForwardEmissivePass(DecalDrawFowardEmissiveSystem drawSystem) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RendererList rendererList) { }

	private void InitPassData(ref PassData passData) { }

	private RendererListParams InitRendererListParams(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

