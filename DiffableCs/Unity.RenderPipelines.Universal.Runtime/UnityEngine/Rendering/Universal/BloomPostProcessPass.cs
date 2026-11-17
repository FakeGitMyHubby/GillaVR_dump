namespace UnityEngine.Rendering.Universal;

internal sealed class BloomPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__17_0; //Field offset: 0x8
		public static BaseRenderFunc<MotionMatrixPassData, RasterGraphContext> <>9__19_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__17_0(PassData data, RasterGraphContext context) { }

		internal void <SetRenderGraphMotionVectorGlobalMatrices>b__19_0(MotionMatrixPassData data, RasterGraphContext context) { }

	}

	public class BloomMipPyramid
	{
		private int m_MipCount; //Field offset: 0x10
		private TextureHandle[] m_MipDownPyramidTextures; //Field offset: 0x18
		private TextureHandle[] m_MipUpPyramidTextures; //Field offset: 0x20
		private string[] m_MipDownPyramidNames; //Field offset: 0x28
		private string[] m_MipUpPyramidNames; //Field offset: 0x30
		private BloomFilterMode m_BloomFilterMode; //Field offset: 0x38
		[CompilerGenerated]
		private TextureHandle <resultTexture>k__BackingField; //Field offset: 0x3C

		public int mipCapacity
		{
			 get { } //Length: 24
		}

		public int mipCount
		{
			 get { } //Length: 8
		}

		internal TextureHandle[] mipDownTextures
		{
			 get { } //Length: 8
		}

		internal TextureHandle[] mipUpTextures
		{
			 get { } //Length: 8
		}

		public TextureHandle resultTexture
		{
			[CompilerGenerated]
			 get { } //Length: 16
			[CompilerGenerated]
			internal set { } //Length: 12
		}

		internal BloomMipPyramid(int size = null) { }

		public int get_mipCapacity() { }

		public int get_mipCount() { }

		internal TextureHandle[] get_mipDownTextures() { }

		internal TextureHandle[] get_mipUpTextures() { }

		[CompilerGenerated]
		public TextureHandle get_resultTexture() { }

		public TextureHandle GetResultMip(int index) { }

		[CompilerGenerated]
		internal void set_resultTexture(TextureHandle value) { }

		internal void Update(RenderGraph renderGraph, Bloom bloom, in TextureDesc bloomSourceDesc) { }

	}

	private class BloomPassData
	{
		internal Material material; //Field offset: 0x10
		internal Material[] mipMaterials; //Field offset: 0x18
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal BloomMipPyramid mipPyramid; //Field offset: 0x30

		public BloomPassData() { }

	}

	internal struct MaterialParams
	{
		internal Vector4 parameters; //Field offset: 0x0
		internal Vector4 parameters2; //Field offset: 0x10
		internal BloomFilterMode bloomFilter; //Field offset: 0x20
		internal bool highQualityFiltering; //Field offset: 0x24
		internal bool enableAlphaOutput; //Field offset: 0x25

		internal bool Equals(ref MaterialParams other) { }

	}

	public static class ShaderConstants
	{
		public static readonly int _Params; //Field offset: 0x0
		public static readonly int _Params2; //Field offset: 0x4
		public static readonly int _SourceTexLowMip; //Field offset: 0x8

		private static ShaderConstants() { }

	}

	public static class ShaderPass
	{
		public const int k_Prefilter = null; //Field offset: 0x0
		public const int k_BlurHorizontal = null; //Field offset: 0x0
		public const int k_BlurVertical = null; //Field offset: 0x0
		public const int k_Upsample = null; //Field offset: 0x0
		public const int k_Kawase = null; //Field offset: 0x0
		public const int k_DualDownsample = null; //Field offset: 0x0
		public const int k_DualUpsample = null; //Field offset: 0x0

	}

	public const int k_MaxPyramidSize = null; //Field offset: 0x0
	private const string k_PassNameKawase = null; //Field offset: 0x0
	private const string k_PassNameDual = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private Material[] m_MaterialPyramid; //Field offset: 0x70
	private MaterialParams m_PrevParams; //Field offset: 0x78
	private BloomMipPyramid m_MipPyramid; //Field offset: 0xA0
	private bool m_IsValid; //Field offset: 0xA8
	private ProfilingSampler m_ProfilingSamplerKawase; //Field offset: 0xB0
	private ProfilingSampler m_ProfilingSamplerDual; //Field offset: 0xB8

	public BloomMipPyramid mipPyramid
	{
		 get { } //Length: 8
	}

	public BloomPostProcessPass(Shader shader) { }

	private TextureHandle BloomDual(RenderGraph renderGraph, in TextureHandle source) { }

	private TextureHandle BloomGaussian(RenderGraph renderGraph, in TextureHandle source) { }

	private TextureHandle BloomKawase(RenderGraph renderGraph, in TextureHandle source) { }

	public static int CalcBloomMipCount(Bloom bloom, in Vector2Int bloomResolution) { }

	public static Vector2Int CalcBloomResolution(Bloom bloom, in TextureDesc bloomSourceDesc) { }

	public override void Dispose() { }

	public BloomMipPyramid get_mipPyramid() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

