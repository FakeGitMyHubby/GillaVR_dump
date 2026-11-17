namespace UnityEngine.Rendering.Universal;

internal sealed class SmaaPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PostProcessingFinalSetupPassData, RasterGraphContext> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__8_0(PostProcessingFinalSetupPassData data, RasterGraphContext context) { }

	}

	public static class ShaderConstants
	{
		public static readonly int _Metrics; //Field offset: 0x0
		public static readonly int _AreaTexture; //Field offset: 0x4
		public static readonly int _SearchTexture; //Field offset: 0x8
		public static readonly int _BlendTexture; //Field offset: 0xC
		public static readonly int _StencilRef; //Field offset: 0x10
		public static readonly int _StencilMask; //Field offset: 0x14

		private static ShaderConstants() { }

	}

	public static class ShaderPass
	{
		public const int k_EdgeDetection = null; //Field offset: 0x0
		public const int k_BlendWeightsCalculation = null; //Field offset: 0x0
		public const int k_NeighborhoodBlending = null; //Field offset: 0x0

	}

	private class SMAAPassData
	{
		internal TextureHandle sourceTexture; //Field offset: 0x10
		internal TextureHandle blendTexture; //Field offset: 0x20
		internal Material material; //Field offset: 0x30

		public SMAAPassData() { }

	}

	private class SMAASetupPassData
	{
		internal Vector4 metrics; //Field offset: 0x10
		internal Texture2D areaTexture; //Field offset: 0x20
		internal Texture2D searchTexture; //Field offset: 0x28
		internal float stencilRef; //Field offset: 0x30
		internal float stencilMask; //Field offset: 0x34
		internal AntialiasingQuality antialiasingQuality; //Field offset: 0x38
		internal Material material; //Field offset: 0x40
		internal TextureHandle sourceTexture; //Field offset: 0x48

		public SMAASetupPassData() { }

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private const string k_passNameEdgeDetection = null; //Field offset: 0x0
	private const string k_passNameBlendWeights = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70
	private Texture2D m_AreaTexture; //Field offset: 0x78
	private Texture2D m_SearchTexture; //Field offset: 0x80
	private GraphicsFormat m_SMAAEdgeFormat; //Field offset: 0x88
	private ProfilingSampler m_ProfilingSamplerEdgeDetection; //Field offset: 0x90
	private ProfilingSampler m_ProfilingSamplerBlendWeights; //Field offset: 0x98

	public SmaaPostProcessPass(Shader shader, Texture2D smaaAreaTexture, Texture2D smaaSearchTexture) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	private static void SetupMaterial(SMAASetupPassData data) { }

}

