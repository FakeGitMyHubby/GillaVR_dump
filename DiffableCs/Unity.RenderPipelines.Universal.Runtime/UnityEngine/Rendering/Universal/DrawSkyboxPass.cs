namespace UnityEngine.Rendering.Universal;

public class DrawSkyboxPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__8_0; //Field offset: 0x8
		public static BaseRenderFunc<UnsafePassData, UnsafeGraphContext> <>9__8_1; //Field offset: 0x10
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__10_0; //Field offset: 0x18
		public static BaseRenderFunc<UnsafePassData, UnsafeGraphContext> <>9__11_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <RenderOffscreen>b__8_0(PassData data, RasterGraphContext context) { }

		internal void <RenderOffscreen>b__8_1(UnsafePassData data, UnsafeGraphContext context) { }

		internal void <RenderOverlayIMGUI>b__11_0(UnsafePassData data, UnsafeGraphContext context) { }

		internal void <RenderOverlayUIToolkitAndUGUI>b__10_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal XRPass xr; //Field offset: 0x10
		internal RendererListHandle skyRendererListHandle; //Field offset: 0x18
		internal Material material; //Field offset: 0x28

		public PassData() { }

	}


	public DrawSkyboxPass(RenderPassEvent evt) { }

	private RendererListHandle CreateSkyBoxRendererList(RenderGraph renderGraph, UniversalCameraData cameraData) { }

	private static void ExecutePass(RasterCommandBuffer cmd, XRPass xr, RendererList rendererList) { }

	private void InitPassData(ref PassData passData, in XRPass xr, in RendererListHandle handle) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, ScriptableRenderContext context, in TextureHandle colorTarget, in TextureHandle depthTarget, Material skyboxMaterial) { }

}

