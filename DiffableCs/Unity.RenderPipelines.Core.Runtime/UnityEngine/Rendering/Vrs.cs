namespace UnityEngine.Rendering;

public static class Vrs
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<VolumeComponent> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OnEnable>b__6_0(VolumeComponent x) { }

	}

	private class ConversionPassData
	{
		public TextureHandle sriTextureHandle; //Field offset: 0x10
		public TextureHandle mainTexHandle; //Field offset: 0x20
		public TextureDimension mainTexDimension; //Field offset: 0x30
		public BufferHandle mainTexLutHandle; //Field offset: 0x34
		public BufferHandle validatedShadingRateFragmentSizeHandle; //Field offset: 0x40
		public ComputeShader computeShader; //Field offset: 0x50
		public int kernelIndex; //Field offset: 0x58
		public Vector4 scaleBias; //Field offset: 0x5C
		public Vector2Int dispatchSize; //Field offset: 0x6C
		public bool yFlip; //Field offset: 0x74

		public ConversionPassData() { }

	}

	private class VisualizationPassData
	{
		public Material material; //Field offset: 0x10
		public TextureHandle source; //Field offset: 0x18
		public BufferHandle lut; //Field offset: 0x28
		public TextureHandle dummy; //Field offset: 0x34
		public Vector4 visualizationParams; //Field offset: 0x44

		public VisualizationPassData() { }

	}

	internal static readonly int shadingRateFragmentSizeCount; //Field offset: 0x0
	private static VrsResources s_VrsResources; //Field offset: 0x8

	private static Vrs() { }

	public static TextureHandle ColorMaskTextureToShadingRateImage(RenderGraph renderGraph, RTHandle sriRtHandle, RTHandle colorMaskRtHandle, bool yFlip) { }

	public static TextureHandle ColorMaskTextureToShadingRateImage(RenderGraph renderGraph, TextureHandle sriTextureHandle, TextureHandle colorMaskHandle, TextureDimension colorMaskDimension, bool yFlip) { }

	public static void ColorMaskTextureToShadingRateImageDispatch(CommandBuffer cmd, RTHandle sriDestination, Texture colorMaskSource, bool yFlip = null) { }

	private static void ConversionDispatch(ComputeCommandBuffer cmd, ConversionPassData conversionPassData) { }

	public static void DisposeResources() { }

	public static void InitializeResources() { }

	public static bool IsColorMaskTextureConversionSupported() { }

	public static bool IsInitialized() { }

	public static void ShadingRateImageToColorMaskTexture(RenderGraph renderGraph, in TextureHandle sriTextureHandle, in TextureHandle colorMaskHandle) { }

	public static void ShadingRateImageToColorMaskTextureBlit(CommandBuffer cmd, RTHandle sriSource, RTHandle colorMaskDestination) { }

}

