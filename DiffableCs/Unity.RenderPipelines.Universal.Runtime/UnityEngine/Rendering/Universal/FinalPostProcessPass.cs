namespace UnityEngine.Rendering.Universal;

internal sealed class FinalPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<DoFGaussianPassData, UnsafeGraphContext> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__9_0(DoFGaussianPassData data, UnsafeGraphContext context) { }

	}

	public enum FilteringOperation : int
	{
		Linear = null,
		Point = null,
		TaaSharpening = null,
		FsrSharpening = null,
	}

	private class PostProcessingFinalBlitPassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal Material material; //Field offset: 0x30
		internal UniversalCameraData cameraData; //Field offset: 0x38
		internal Tonemapping tonemapping; //Field offset: 0x40
		internal FilteringOperation filteringOperation; //Field offset: 0x48
		internal Operation hdrOperations; //Field offset: 0x4C
		internal FilmGrainParams filmGrain; //Field offset: 0x50
		internal DitheringParams dithering; //Field offset: 0x70
		internal bool applySrgbEncoding; //Field offset: 0x88
		internal bool applyFxaa; //Field offset: 0x89

		public PostProcessingFinalBlitPassData() { }

	}

	public static class ShaderConstants
	{
		public static readonly int _SourceSize; //Field offset: 0x0
		public static readonly int _BlitScaleBias; //Field offset: 0x4
		public static readonly int _BlitTexture; //Field offset: 0x8

		private static ShaderConstants() { }

	}

	private Material m_Material; //Field offset: 0x68
	private Texture2D[] m_FilmGrainTextures; //Field offset: 0x70
	private bool m_IsValid; //Field offset: 0x78
	private Texture m_DitherTexture; //Field offset: 0x80
	private FilteringOperation m_FilteringOperation; //Field offset: 0x88
	private Operation m_HdrOperations; //Field offset: 0x8C
	private bool m_ApplySrgbEncoding; //Field offset: 0x90
	private bool m_ApplyFxaa; //Field offset: 0x91
	private bool m_RenderOverlayUI; //Field offset: 0x92

	public FinalPostProcessPass(Shader shader, Texture2D[] filmGrainTextures) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void Setup(Texture ditherTexture, FilteringOperation filteringOperation, Operation hdrOperations, bool applySrgbEncoding, bool applyFxaa, bool renderOverlayUI) { }

}

