//Type is in global namespace

public class OnTilePostProcessPass : ScriptableRenderPass
{
	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal TextureHandle destination; //Field offset: 0x20
		internal TextureHandle lutTexture; //Field offset: 0x30
		internal TextureHandle userLutTexture; //Field offset: 0x40
		internal Material material; //Field offset: 0x50
		internal int shaderPass; //Field offset: 0x58
		internal Vector4 scaleBias; //Field offset: 0x5C
		internal bool useXRVisibilityMesh; //Field offset: 0x6C
		internal XRPass xr; //Field offset: 0x70
		internal int msaaSamples; //Field offset: 0x78
		internal bool useTextureReadFallback; //Field offset: 0x7C

		public PassData() { }

	}

	private static class ShaderConstants
	{
		public static readonly int _Vignette_Params1; //Field offset: 0x0
		public static readonly int _Vignette_Params2; //Field offset: 0x4
		public static readonly int _Vignette_ParamsXR; //Field offset: 0x8
		public static readonly int _Lut_Params; //Field offset: 0xC
		public static readonly int _UserLut_Params; //Field offset: 0x10
		public static readonly int _InternalLut; //Field offset: 0x14
		public static readonly int _UserLut; //Field offset: 0x18

		private static ShaderConstants() { }

	}

	private const string m_FallbackPassName = null; //Field offset: 0x0
	private const string m_PassName = null; //Field offset: 0x0
	private static readonly int s_BlitScaleBias; //Field offset: 0x0
	private static readonly int s_BlitTexture; //Field offset: 0x4
	private static Vector4 s_CachedPeripheralVignetteCenter; //Field offset: 0x8
	internal readonly bool k_SupportsMultisampleShaderResolve; //Field offset: 0x5C
	internal bool m_UseTextureReadFallback; //Field offset: 0x5D
	private RTHandle m_UserLut; //Field offset: 0x60
	private Material m_OnTileUberMaterial; //Field offset: 0x68
	private int m_DitheringTextureIndex; //Field offset: 0x70
	private PostProcessData m_PostProcessData; //Field offset: 0x78
	private int m_PassOnTile; //Field offset: 0x80
	private int m_PassOnTileMsaa; //Field offset: 0x84
	private int m_PassTextureSample; //Field offset: 0x88
	private int m_PassOnTileVis; //Field offset: 0x8C
	private int m_PassOnTileMsaaVis; //Field offset: 0x90
	private int m_PassTexureSampleVis; //Field offset: 0x94

	private static OnTilePostProcessPass() { }

	internal OnTilePostProcessPass(PostProcessData postProcessData) { }

	public void Dispose() { }

	private static void ExecuteFBFetchPass(PassData data, RasterGraphContext context) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal void Setup(ref Material onTileUberMaterial) { }

	private void SetupDithering(Material onTileUberMaterial, UniversalCameraData cameraData, PostProcessData data) { }

	private void SetupGrain(Material onTileUberMaterial, UniversalCameraData cameraData, FilmGrain filmgrain, PostProcessData data) { }

	private void SetupLut(Material material, ColorLookup colorLookup, ColorAdjustments colorAdjustments, int lutSize) { }

	private void SetupTonemapping(Material onTileUberMaterial, Tonemapping tonemapping, bool isHdrGrading) { }

	private void SetupVignette(Material material, XRPass xrPass, int width, int height, Vignette vignette) { }

	private TextureHandle TryGetCachedUserLutTextureHandle(ColorLookup colorLookup, RenderGraph renderGraph) { }

}

