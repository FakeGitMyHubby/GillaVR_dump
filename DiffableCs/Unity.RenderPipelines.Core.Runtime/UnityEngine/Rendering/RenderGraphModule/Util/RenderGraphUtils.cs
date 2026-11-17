namespace UnityEngine.Rendering.RenderGraphModule.Util;

[Extension]
public static class RenderGraphUtils
{
	public enum BlitFilterMode : int
	{
		ClampNearest = null,
		ClampBilinear = null,
	}

	public struct BlitMaterialParameters
	{
		private static readonly int blitTextureProperty; //Field offset: 0x0
		private static readonly int blitSliceProperty; //Field offset: 0x4
		private static readonly int blitMipProperty; //Field offset: 0x8
		private static readonly int blitScaleBias; //Field offset: 0xC
		public TextureHandle source; //Field offset: 0x0
		public TextureHandle destination; //Field offset: 0x10
		public Vector2 scale; //Field offset: 0x20
		public Vector2 offset; //Field offset: 0x28
		public int sourceSlice; //Field offset: 0x30
		public int destinationSlice; //Field offset: 0x34
		public int numSlices; //Field offset: 0x38
		public int sourceMip; //Field offset: 0x3C
		public int destinationMip; //Field offset: 0x40
		public int numMips; //Field offset: 0x44
		public Material material; //Field offset: 0x48
		public int shaderPass; //Field offset: 0x50
		public MaterialPropertyBlock propertyBlock; //Field offset: 0x58
		public int sourceTexturePropertyID; //Field offset: 0x60
		public int sourceSlicePropertyID; //Field offset: 0x64
		public int sourceMipPropertyID; //Field offset: 0x68
		public int scaleBiasPropertyID; //Field offset: 0x6C
		public FullScreenGeometryType geometry; //Field offset: 0x70

		private static BlitMaterialParameters() { }

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass) { }

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass) { }

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass, MaterialPropertyBlock mpb, int destinationSlice, int destinationMip, int numSlices = null, int numMips = null, int sourceSlice = null, int sourceMip = null, FullScreenGeometryType geometry = null, int sourceTexturePropertyID = null, int sourceSlicePropertyID = null, int sourceMipPropertyID = null) { }

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass, MaterialPropertyBlock mpb, int destinationSlice, int destinationMip, int numSlices = null, int numMips = null, int sourceSlice = null, int sourceMip = null, FullScreenGeometryType geometry = null, int sourceTexturePropertyID = null, int sourceSlicePropertyID = null, int sourceMipPropertyID = null, int scaleBiasPropertyID = null) { }

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass, MaterialPropertyBlock mpb, FullScreenGeometryType geometry = null, int sourceTexturePropertyID = null, int sourceSlicePropertyID = null, int sourceMipPropertyID = null) { }

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass, MaterialPropertyBlock mpb, FullScreenGeometryType geometry = null, int sourceTexturePropertyID = null, int sourceSlicePropertyID = null, int sourceMipPropertyID = null, int scaleBiasPropertyID = null) { }

	}

	private class BlitMaterialPassData
	{
		public int sourceTexturePropertyID; //Field offset: 0x10
		public TextureHandle source; //Field offset: 0x14
		public TextureHandle destination; //Field offset: 0x24
		public Vector2 scale; //Field offset: 0x34
		public Vector2 offset; //Field offset: 0x3C
		public Material material; //Field offset: 0x48
		public int shaderPass; //Field offset: 0x50
		public MaterialPropertyBlock propertyBlock; //Field offset: 0x58
		public int sourceSlice; //Field offset: 0x60
		public int destinationSlice; //Field offset: 0x64
		public int numSlices; //Field offset: 0x68
		public int sourceMip; //Field offset: 0x6C
		public int destinationMip; //Field offset: 0x70
		public int numMips; //Field offset: 0x74
		public FullScreenGeometryType geometry; //Field offset: 0x78
		public int sourceSlicePropertyID; //Field offset: 0x7C
		public int sourceMipPropertyID; //Field offset: 0x80
		public int scaleBiasPropertyID; //Field offset: 0x84
		public bool isXR; //Field offset: 0x88

		public BlitMaterialPassData() { }

	}

	private class BlitPassData
	{
		public TextureHandle source; //Field offset: 0x10
		public TextureHandle destination; //Field offset: 0x20
		public Vector2 scale; //Field offset: 0x30
		public Vector2 offset; //Field offset: 0x38
		public int sourceSlice; //Field offset: 0x40
		public int destinationSlice; //Field offset: 0x44
		public int numSlices; //Field offset: 0x48
		public int sourceMip; //Field offset: 0x4C
		public int destinationMip; //Field offset: 0x50
		public int numMips; //Field offset: 0x54
		public BlitFilterMode filterMode; //Field offset: 0x58
		public bool isXR; //Field offset: 0x5C
		public bool isDepth; //Field offset: 0x5D

		public BlitPassData() { }

	}

	private class CopyPassData
	{
		public bool isMSAA; //Field offset: 0x10
		public bool force2DForXR; //Field offset: 0x11

		public CopyPassData() { }

	}

	public enum FullScreenGeometryType : int
	{
		Mesh = null,
		ProceduralTriangle = null,
		ProceduralQuad = null,
	}

	public struct RenderPassInfo
	{
		public RenderGraphPassType type; //Field offset: 0x0
		public string name; //Field offset: 0x8

	}

	private static MaterialPropertyBlock s_PropertyBlock; //Field offset: 0x0
	private static Vector4 s_BlitScaleBias; //Field offset: 0x8

	private static RenderGraphUtils() { }

	[Extension]
	public static IBaseRenderGraphBuilder AddBlitPass(RenderGraph graph, TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, int sourceSlice = null, int destinationSlice = null, int numSlices = null, int sourceMip = null, int destinationMip = null, int numMips = null, BlitFilterMode filterMode = null, string passName = null, bool returnBuilder = null, string file = null, int line = null) { }

	[Extension]
	public static IBaseRenderGraphBuilder AddBlitPass(RenderGraph graph, BlitMaterialParameters blitParameters, string passName = null, bool returnBuilder = null, string file = null, int line = null) { }

	[Extension]
	public static IBaseRenderGraphBuilder AddCopyPass(RenderGraph graph, TextureHandle source, TextureHandle destination, string passName = null, bool returnBuilder = null, string file = null, int line = null) { }

	[Extension]
	public static void AddCopyPass(RenderGraph graph, TextureHandle source, TextureHandle destination, int sourceSlice, int destinationSlice = null, int sourceMip = null, int destinationMip = null, string passName = null, string file = null, int line = null) { }

	private static void BlitMaterialRenderFunc(BlitMaterialPassData data, UnsafeGraphContext context) { }

	private static void BlitRenderFunc(BlitPassData data, UnsafeGraphContext context) { }

	[Extension]
	public static bool CanAddCopyPass(RenderGraph graph, TextureHandle source, TextureHandle destination) { }

	public static bool CanAddCopyPassMSAA() { }

	public static bool CanAddCopyPassMSAA(in TextureDesc sourceDesc) { }

	public static bool CanAddCopyPassMSAA(bool bindTextureMS) { }

	private static void CopyRenderFunc(CopyPassData data, RasterGraphContext rgContext) { }

	internal static bool IsFramebufferFetchEmulationMSAASupportedOnCurrentPlatform() { }

	[Extension]
	public static bool IsFramebufferFetchSupportedOnCurrentPlatform(RenderGraph graph, in TextureHandle tex) { }

	internal static bool IsTextureXR(ref RenderTargetInfo destDesc, int sourceSlice, int destinationSlice, int numSlices, int numMips) { }

}

