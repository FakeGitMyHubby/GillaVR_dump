namespace UnityEngine.Rendering.Universal;

internal sealed class DepthOfFieldGaussianPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<DoFBokehPassData, UnsafeGraphContext> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__11_0(DoFBokehPassData data, UnsafeGraphContext context) { }

	}

	private class DoFGaussianPassData
	{
		internal Material material; //Field offset: 0x10
		internal Material materialCoC; //Field offset: 0x18
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal TextureHandle depthTexture; //Field offset: 0x30
		internal TextureHandle halfCoCTexture; //Field offset: 0x40
		internal TextureHandle fullCoCTexture; //Field offset: 0x50
		internal TextureHandle pingTexture; //Field offset: 0x60
		internal TextureHandle pongTexture; //Field offset: 0x70
		internal RenderTargetIdentifier[] multipleRenderTargets; //Field offset: 0x80
		internal TextureHandle destination; //Field offset: 0x88
		internal Vector3 cocParams; //Field offset: 0x98
		internal int downsample; //Field offset: 0xA4
		internal bool highQualitySamplingValue; //Field offset: 0xA8
		internal bool enableAlphaOutput; //Field offset: 0xA9

		public DoFGaussianPassData() { }

	}

	public static class ShaderConstants
	{
		public static readonly int _ColorTexture; //Field offset: 0x0
		public static readonly int _CameraDepthTextureID; //Field offset: 0x4
		public static readonly int _SourceSize; //Field offset: 0x8
		public static readonly int _DownSampleScaleFactor; //Field offset: 0xC
		public static readonly int _CoCParams; //Field offset: 0x10
		public static readonly int _FullCoCTexture; //Field offset: 0x14
		public static readonly int _HalfCoCTexture; //Field offset: 0x18

		private static ShaderConstants() { }

	}

	public static class ShaderPass
	{
		public const int k_ComputeCoc = null; //Field offset: 0x0
		public const int k_DownscalePrefilter = null; //Field offset: 0x0
		public const int k_BlurH = null; //Field offset: 0x0
		public const int k_BlurV = null; //Field offset: 0x0
		public const int k_Composite = null; //Field offset: 0x0

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private const int k_DownSample = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private Material m_MaterialCoc; //Field offset: 0x70
	private bool m_IsValid; //Field offset: 0x78
	private GraphicsFormat m_CoCFormat; //Field offset: 0x7C

	public DepthOfFieldGaussianPostProcessPass(Shader shader) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

