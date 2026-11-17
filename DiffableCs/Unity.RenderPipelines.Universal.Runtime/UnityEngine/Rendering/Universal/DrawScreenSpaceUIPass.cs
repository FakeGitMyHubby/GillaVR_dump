namespace UnityEngine.Rendering.Universal;

internal class DrawScreenSpaceUIPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<UnsafePassData, UnsafeGraphContext> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__2_0(UnsafePassData data, UnsafeGraphContext unsafeContext) { }

	}

	private class PassData
	{
		internal RendererListHandle rendererList; //Field offset: 0x10

		public PassData() { }

	}

	private class UnsafePassData
	{
		internal RendererListHandle rendererList; //Field offset: 0x10
		internal TextureHandle colorTarget; //Field offset: 0x1C

		public UnsafePassData() { }

	}


	public DrawScreenSpaceUIPass(RenderPassEvent evt) { }

	private static void ConfigureDepthDescriptor(ref RenderTextureDescriptor descriptor, GraphicsFormat depthStencilFormat, int screenWidth, int screenHeight) { }

	internal static void ConfigureOffscreenUITextureDesc(ref TextureDesc textureDesc) { }

	public void Dispose() { }

	private static void ExecutePass(RasterCommandBuffer commandBuffer, PassData passData, RendererList rendererList) { }

	private static void ExecutePass(UnsafeCommandBuffer commandBuffer, UnsafePassData passData, RendererList rendererList) { }

	internal void RenderOffscreen(RenderGraph renderGraph, ContextContainer frameData, GraphicsFormat depthStencilFormat, TextureHandle overlayUITexture) { }

	internal void RenderOverlay(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle colorBuffer, in TextureHandle depthBuffer) { }

	internal void RenderOverlayIMGUI(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle colorBuffer, in TextureHandle depthBuffer) { }

	internal void RenderOverlayUIToolkitAndUGUI(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle colorBuffer, in TextureHandle depthBuffer) { }

}

