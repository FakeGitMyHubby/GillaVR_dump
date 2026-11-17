namespace UnityEngine.Rendering.Universal.Internal;

internal class DrawObjectsWithRenderingLayersPass : DrawObjectsPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__15_0(PassData data, RasterGraphContext context) { }

	}

	private class RenderingLayersPassData
	{
		internal PassData basePassData; //Field offset: 0x10
		internal MaskSize maskSize; //Field offset: 0x18

		public RenderingLayersPassData() { }

	}


	public DrawObjectsWithRenderingLayersPass(URPProfileId profilerTag, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle colorTarget, in TextureHandle renderingLayersTexture, in TextureHandle depthTarget, in TextureHandle mainShadowsTexture, in TextureHandle additionalShadowsTexture, MaskSize maskSize, uint batchLayerMask = null) { }

}

