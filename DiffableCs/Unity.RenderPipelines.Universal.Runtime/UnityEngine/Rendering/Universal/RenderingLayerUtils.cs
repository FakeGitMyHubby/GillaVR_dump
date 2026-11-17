namespace UnityEngine.Rendering.Universal;

internal static class RenderingLayerUtils
{
	public enum Event : int
	{
		DepthNormalPrePass = null,
		Opaque = null,
	}

	private class ScreenSpaceShadowsPostPass : ScriptableRenderPass
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__7_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal void <RecordRenderGraph>b__7_0(PassData data, UnsafeGraphContext rgContext) { }

		}

		internal class PassData
		{
			internal UniversalShadowData shadowData; //Field offset: 0x10

			public PassData() { }

		}


		internal ScreenSpaceShadowsPostPass() { }

		private static void ExecutePass(RasterCommandBuffer cmd, UniversalShadowData shadowData) { }

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	}


	private static Event Combine(Event a, Event b) { }

	private static MaskSize Combine(MaskSize a, MaskSize b) { }

	public static void CombineRendererEvents(bool isDeferred, int msaaSampleCount, Event rendererEvent, ref Event combinedEvent) { }

	private static int GetBits(MaskSize maskSize) { }

	public static GraphicsFormat GetFormat(MaskSize maskSize) { }

	private static MaskSize GetMaskSize(int bits) { }

	public static bool RequireRenderingLayers(UniversalRenderer universalRenderer, List<ScriptableRendererFeature> rendererFeatures, int msaaSampleCount, out Event combinedEvent, out MaskSize combinedMaskSize) { }

	internal static bool RequireRenderingLayers(List<ScriptableRendererFeature> rendererFeatures, RenderingMode renderingMode, bool accurateGbufferNormals, int msaaSampleCount, out Event combinedEvent, out MaskSize combinedMaskSize) { }

	public static void SetupProperties(CommandBuffer cmd, MaskSize maskSize) { }

	internal static void SetupProperties(RasterCommandBuffer cmd, MaskSize maskSize) { }

	public static uint ToValidRenderingLayers(uint renderingLayers) { }

}

