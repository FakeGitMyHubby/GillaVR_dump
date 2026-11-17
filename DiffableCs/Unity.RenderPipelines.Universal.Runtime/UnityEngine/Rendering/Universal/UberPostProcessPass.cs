namespace UnityEngine.Rendering.Universal;

internal sealed class UberPostProcessPass : PostProcessPass
{
	internal struct BloomParams
	{
		public TextureHandle activeBloomTexture; //Field offset: 0x0
		public Vector4 bloomParams; //Field offset: 0x10
		public Texture dirtTexture; //Field offset: 0x20
		public Vector4 dirtScaleOffset; //Field offset: 0x28
		public float dirtIntensity; //Field offset: 0x38
		public bool highQualityFiltering; //Field offset: 0x3C

		public void Apply(Material material) { }

		public static void CalcBloomParams(Bloom bloom, in TextureDesc srcDesc, out Vector4 bloomParams, out bool highQualityFiltering, out Texture dirtTexture, out Vector4 dirtScaleOffset, out float dirtIntensity) { }

		public bool IsActive() { }

		public void Setup(Bloom bloom, in TextureDesc srcDesc, TextureHandle activeBloomTexture) { }

	}

	internal struct ChromaticAberrationParams
	{
		public float chromaticAberrationIntensity; //Field offset: 0x0
		public bool chromaticAberrationActive; //Field offset: 0x4

		public void Apply(Material material) { }

		public bool IsActive() { }

		public void Setup(ChromaticAberration chromaticAberration) { }

	}

	internal struct DitheringParams
	{
		public Texture activeDitherTexture; //Field offset: 0x0
		public Vector4 tilingParams; //Field offset: 0x8

		public void Apply(Material material) { }

		public bool IsActive() { }

		public void Setup(Texture ditherTexture, int pixelWidth, int pixelHeight) { }

	}

	internal struct FilmGrainParams
	{
		private const float k_FilmGrainIntensityScale = null; //Field offset: 0x0
		public Texture activeGrainTexture; //Field offset: 0x0
		public Vector4 tilingParams; //Field offset: 0x8
		public Vector2 grainParams; //Field offset: 0x18

		public void Apply(Material material) { }

		public static void CalcFilmGrainParams(FilmGrain filmGrain, Texture2D[] filmGrainTextures, out Texture grainTexture, out Vector2 grainParams) { }

		public bool IsActive() { }

		public void Setup(FilmGrain filmGrain, Texture2D[] filmGrainTextures, int pixelWidth, int pixelHeight) { }

	}

	public enum FilteringOperation : int
	{
		Linear = null,
		Point = null,
	}

	internal struct LensDistortionParams
	{
		public Vector4 lensDistortionParams1; //Field offset: 0x0
		public Vector4 lensDistortionParams2; //Field offset: 0x10
		public bool lensDistortionActive; //Field offset: 0x20

		public void Apply(Material material) { }

		public static void CalcLensDistortionParams(LensDistortion lensDistortion, out Vector4 lensDistortionParams1, out Vector4 lensDistortionParams2) { }

		public bool IsActive() { }

		public void Setup(LensDistortion lensDistortion, bool isSceneViewCamera) { }

	}

	internal struct LutParams
	{
		public TextureHandle internalLutTexture; //Field offset: 0x0
		public TextureHandle activeUserLutTexture; //Field offset: 0x10
		public Vector4 internalLutParams; //Field offset: 0x20
		public Vector4 userLutParams; //Field offset: 0x30

		public void Apply(Material material) { }

		public static void CalcColorLutParams(ColorAdjustments colorAdjustments, ColorLookup colorLookup, int lutHeight, out Vector4 internalLutParams, out Vector4 userLutParams) { }

		public void Setup(ColorAdjustments colorAdjustments, ColorLookup colorLookup, int lutHeight, TextureHandle internalLutTexture, TextureHandle activeUserLutTexture) { }

	}

	public static class ShaderConstants
	{

	}

	internal static class ShaderConstants
	{
		public static readonly int _Distortion_Params1; //Field offset: 0x0
		public static readonly int _Distortion_Params2; //Field offset: 0x4
		public static readonly int _Chroma_Params; //Field offset: 0x8
		public static readonly int _Vignette_Params1; //Field offset: 0xC
		public static readonly int _Vignette_Params2; //Field offset: 0x10
		public static readonly int _Vignette_ParamsXR; //Field offset: 0x14
		public static readonly int _InternalLut; //Field offset: 0x18
		public static readonly int _Lut_Params; //Field offset: 0x1C
		public static readonly int _UserLut; //Field offset: 0x20
		public static readonly int _UserLut_Params; //Field offset: 0x24
		public static readonly int _Bloom_Texture; //Field offset: 0x28
		public static readonly int _Bloom_Params; //Field offset: 0x2C
		public static readonly int _LensDirt_Texture; //Field offset: 0x30
		public static readonly int _LensDirt_Params; //Field offset: 0x34
		public static readonly int _LensDirt_Intensity; //Field offset: 0x38

		private static ShaderConstants() { }

	}

	private class UberPostPassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal TextureHandle internalLutTexture; //Field offset: 0x30
		internal Material material; //Field offset: 0x40
		internal UniversalCameraData cameraData; //Field offset: 0x48
		internal Tonemapping tonemapping; //Field offset: 0x50
		internal FilteringOperation filteringOperation; //Field offset: 0x58
		internal Operation hdrOperations; //Field offset: 0x5C
		internal bool isHdrGrading; //Field offset: 0x60
		internal LutParams lut; //Field offset: 0x64
		internal BloomParams bloom; //Field offset: 0xA8
		internal LensDistortionParams lensDistortion; //Field offset: 0xE8
		internal ChromaticAberrationParams chromaticAberration; //Field offset: 0x10C
		internal VignetteParams vignette; //Field offset: 0x114
		internal FilmGrainParams filmGrain; //Field offset: 0x148
		internal DitheringParams dither; //Field offset: 0x168
		internal bool isActiveTargetBackBuffer; //Field offset: 0x180
		internal bool useFastSRGBLinearConversion; //Field offset: 0x181
		internal bool requireSRGBConversionBlit; //Field offset: 0x182

		public UberPostPassData() { }

	}

	internal struct VignetteParams
	{
		public Vector4 vignetteParams1; //Field offset: 0x0
		public Vector4 vignetteParams2; //Field offset: 0x10
		public Vector4 vignetteXRCenter; //Field offset: 0x20
		public bool hasXRCenter; //Field offset: 0x30

		public void Apply(Material material) { }

		public static void CalcVignetteParams(Vignette vignette, int width, int height, XRPass xrPass, out Vector4 vignetteParams1, out Vector4 vignetteParams2) { }

		public void Setup(Vignette vignette, int width, int height, XRPass xrPass) { }

	}

	private const string _CameraColorAfterPostProcessingName = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private Texture2D[] m_FilmGrainTextures; //Field offset: 0x70
	private Texture m_DitherTexture; //Field offset: 0x78
	private RTHandle m_UserLut; //Field offset: 0x80
	private FilteringOperation m_FilteringOperation; //Field offset: 0x88
	private Operation m_HdrOperations; //Field offset: 0x8C
	private bool m_IsValid; //Field offset: 0x90
	private bool m_IsFinalPass; //Field offset: 0x91
	private bool m_RequireSRGBConversionBlit; //Field offset: 0x92
	private bool m_RenderOverlayUI; //Field offset: 0x93

	public UberPostProcessPass(Shader shader, Texture2D[] filmGrainTextures) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void Setup(Texture ditherTexture, FilteringOperation filteringOperation, Operation hdrOperations, bool requireSRGBConversionBlit, bool isFinalPass, bool renderOverlayUI) { }

	private TextureHandle TryGetCachedUserLutTextureHandle(RenderGraph renderGraph, ColorLookup colorLookup) { }

}

