namespace UnityEngine.Rendering.Universal;

public static class PostProcessUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public PassData passData; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <Render>b__0(PassData data, RasterGraphContext context) { }

	}


	internal static Vector4 CalcNoiseTextureTilingParams(Texture noiseTexture, int cameraPixelWidth, int cameraPixelHeight, Vector2 offset) { }

	internal static Vector4 CalcShaderSourceSize(float width, float height, RenderTexture rt) { }

	internal static Vector4 CalcShaderSourceSize(float width, float height, bool useDynamicScale) { }

	internal static Vector4 CalcShaderSourceSize(RTHandle source) { }

	[Obsolete("This method is obsolete. Use ConfigureDithering override that takes camera pixel width and height instead. #from(2021.1)")]
	public static int ConfigureDithering(PostProcessData data, int index, Camera camera, Material material) { }

	public static int ConfigureDithering(PostProcessData data, int index, int cameraPixelWidth, int cameraPixelHeight, Material material) { }

	internal static void ConfigureDitheringMaterial(Material material, Texture noiseTexture, Vector4 tilingParams) { }

	public static void ConfigureFilmGrain(PostProcessData data, FilmGrain settings, int cameraPixelWidth, int cameraPixelHeight, Material material) { }

	[Obsolete("This method is obsolete. Use ConfigureFilmGrain override that takes camera pixel width and height instead. #from(2021.1)")]
	public static void ConfigureFilmGrain(PostProcessData data, FilmGrain settings, Camera camera, Material material) { }

	internal static void ConfigureFilmGrainMaterial(Material material, Texture grainTexture, Vector2 grainParams, Vector4 tilingParams) { }

	internal static TextureHandle CreateCompatibleTexture(RenderGraph renderGraph, in TextureDesc desc, string name, bool clear, FilterMode filterMode) { }

	internal static TextureHandle CreateCompatibleTexture(RenderGraph renderGraph, in TextureHandle source, string name, bool clear, FilterMode filterMode) { }

	internal static TextureDesc GetCompatibleDescriptor(TextureDesc desc) { }

	internal static TextureDesc GetCompatibleDescriptor(TextureDesc desc, int width, int height, GraphicsFormat format) { }

	internal static Vector2 GetRandomOffset2D() { }

	internal static bool IsFsrEnabled(UniversalCameraData cameraData) { }

	internal static bool IsFxaaEnabled(UniversalCameraData cameraData) { }

	internal static Material LoadShader(Shader shader, string passName = null) { }

	internal static void MakeCompatible(ref TextureDesc desc) { }

	internal static bool RequireHDROutput(UniversalCameraData cameraData) { }

	internal static void ScaleViewport(RasterCommandBuffer cmd, RTHandle dest, UniversalCameraData cameraData, bool isActiveTargetBackBuffer) { }

	internal static void ScaleViewportAndBlit(RasterGraphContext context, in TextureHandle sourceTexture, in TextureHandle destTexture, UniversalCameraData cameraData, Material material, bool isActiveTargetBackBuffer) { }

	internal static void ScaleViewportAndDrawVisibilityMesh(RasterGraphContext context, in TextureHandle sourceTexture, in TextureHandle destTexture, UniversalCameraData cameraData, Material material, bool isActiveTargetBackBuffer) { }

	internal static void SetGlobalShaderSourceSize(RasterCommandBuffer cmd, float width, float height, RenderTexture rt) { }

	internal static void SetGlobalShaderSourceSize(RasterCommandBuffer cmd, float width, float height, bool useDynamicScale) { }

	internal static void SetGlobalShaderSourceSize(CommandBuffer cmd, float width, float height, RenderTexture rt) { }

	internal static void SetGlobalShaderSourceSize(RasterCommandBuffer cmd, RTHandle source) { }

	internal static void SetGlobalShaderSourceSize(CommandBuffer cmd, RTHandle source) { }

	internal static void SetupHDROutput(Material material, HDRDisplayInformation hdrDisplayInformation, ColorGamut hdrDisplayColorGamut, Tonemapping tonemapping, Operation hdrOperations, bool rendersOverlayUI) { }

	internal static void SetupXRUVRemapping(Material material, XRPass xrPass) { }

}

