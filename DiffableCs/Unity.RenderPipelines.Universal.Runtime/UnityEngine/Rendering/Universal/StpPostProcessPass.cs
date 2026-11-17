namespace UnityEngine.Rendering.Universal;

internal sealed class StpPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<StopNaNsPassData, RasterGraphContext> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__6_0(StopNaNsPassData data, RasterGraphContext context) { }

	}

	public const string k_UpscaledColorTargetName = null; //Field offset: 0x0
	private Texture2D[] m_BlueNoise16LTex; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70

	public StpPostProcessPass(Texture2D[] blueNoise16LTex) { }

	public override void Dispose() { }

	public static TextureDesc GetStpTargetDesc(in TextureDesc sourceDesc, UniversalCameraData cameraData) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

