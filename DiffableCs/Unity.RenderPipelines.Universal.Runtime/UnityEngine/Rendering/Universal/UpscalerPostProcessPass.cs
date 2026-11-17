namespace UnityEngine.Rendering.Universal;

internal sealed class UpscalerPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<UberPostPassData, RasterGraphContext> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__16_0(UberPostPassData data, RasterGraphContext context) { }

	}

	public static class ShaderConstants
	{

	}

	private class UpdateCameraResolutionPassData
	{
		internal Vector2Int newCameraTargetSize; //Field offset: 0x10

		public UpdateCameraResolutionPassData() { }

	}

	public const string k_UpscaledColorTargetName = null; //Field offset: 0x0
	private Texture2D[] m_BlueNoise16LTex; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70

	public UpscalerPostProcessPass(Texture2D[] blueNoise16LTex) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal static void UpdateCameraResolution(RenderGraph renderGraph, UniversalCameraData cameraData, Vector2Int newCameraTargetSize) { }

}

