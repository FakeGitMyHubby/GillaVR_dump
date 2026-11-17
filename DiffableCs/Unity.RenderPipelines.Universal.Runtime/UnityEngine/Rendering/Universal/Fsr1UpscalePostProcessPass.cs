namespace UnityEngine.Rendering.Universal;

internal sealed class Fsr1UpscalePostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PostProcessingFinalBlitPassData, RasterGraphContext> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__14_0(PostProcessingFinalBlitPassData data, RasterGraphContext context) { }

	}

	private class PostProcessingFinalFSRScalePassData
	{
		internal Material material; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x18
		internal Vector2 fsrInputSize; //Field offset: 0x28
		internal Vector2 fsrOutputSize; //Field offset: 0x30
		internal bool enableAlphaOutput; //Field offset: 0x38

		public PostProcessingFinalFSRScalePassData() { }

	}

	public static class ShaderConstants
	{

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70
	private TextureDesc m_UpscaledDesc; //Field offset: 0x78

	public Fsr1UpscalePostProcessPass(Shader shader) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void Setup(TextureDesc upscaledDesc) { }

}

