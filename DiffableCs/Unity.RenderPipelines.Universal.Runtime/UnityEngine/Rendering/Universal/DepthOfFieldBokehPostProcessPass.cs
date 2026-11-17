namespace UnityEngine.Rendering.Universal;

internal sealed class DepthOfFieldBokehPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<BloomPassData, UnsafeGraphContext> <>9__18_0; //Field offset: 0x8
		public static BaseRenderFunc<BloomPassData, UnsafeGraphContext> <>9__19_0; //Field offset: 0x10
		public static BaseRenderFunc<BloomPassData, UnsafeGraphContext> <>9__20_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <BloomDual>b__20_0(BloomPassData data, UnsafeGraphContext context) { }

		internal void <BloomGaussian>b__18_0(BloomPassData data, UnsafeGraphContext context) { }

		internal void <BloomKawase>b__19_0(BloomPassData data, UnsafeGraphContext context) { }

	}

	private class DoFBokehPassData
	{
		internal Material material; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x18
		internal TextureHandle depthTexture; //Field offset: 0x28
		internal TextureHandle halfCoCTexture; //Field offset: 0x38
		internal TextureHandle fullCoCTexture; //Field offset: 0x48
		internal TextureHandle pingTexture; //Field offset: 0x58
		internal TextureHandle pongTexture; //Field offset: 0x68
		internal TextureHandle destinationTexture; //Field offset: 0x78
		internal Vector4[] bokehKernel; //Field offset: 0x88
		internal Vector4 cocParams; //Field offset: 0x90
		internal int downSample; //Field offset: 0xA0
		internal float uvMargin; //Field offset: 0xA4
		internal bool useFastSRGBLinearConversion; //Field offset: 0xA8
		internal bool enableAlphaOutput; //Field offset: 0xA9

		public DoFBokehPassData() { }

	}

	public static class ShaderConstants
	{
		public static readonly int _CameraDepthTextureID; //Field offset: 0x0
		public static readonly int _SourceSize; //Field offset: 0x4
		public static readonly int _FullCoCTexture; //Field offset: 0x8
		public static readonly int _DofTexture; //Field offset: 0xC
		public static readonly int _CoCParams; //Field offset: 0x10
		public static readonly int _BokehKernel; //Field offset: 0x14
		public static readonly int _BokehConstants; //Field offset: 0x18
		public static readonly int _DownSampleScaleFactor; //Field offset: 0x1C

		private static ShaderConstants() { }

	}

	public static class ShaderPass
	{
		public const int k_ComputeCoc = null; //Field offset: 0x0
		public const int k_DownscalePrefilter = null; //Field offset: 0x0
		public const int k_Blur = null; //Field offset: 0x0
		public const int k_PostFilter = null; //Field offset: 0x0
		public const int k_Composite = null; //Field offset: 0x0

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private const int k_DownSample = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70
	private Vector4[] m_BokehKernel; //Field offset: 0x78
	private int m_BokehHash; //Field offset: 0x80
	private float m_BokehMaxRadius; //Field offset: 0x84
	private float m_BokehRcpAspect; //Field offset: 0x88

	public DepthOfFieldBokehPostProcessPass(Shader shader) { }

	public override void Dispose() { }

	public static float GetMaxBokehRadiusInPixels(float viewportHeight) { }

	private static void PrepareBokehKernel(ref Vector4[] bokehKernel, int bladeCount, float bladeCurvature, float bladeRotation, float maxRadius, float rcpAspect) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

