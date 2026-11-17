namespace UnityEngine.Rendering;

public static class Blitter
{
	private static class BlitShaderIDs
	{
		public static readonly int _BlitTexture; //Field offset: 0x0
		public static readonly int _BlitCubeTexture; //Field offset: 0x4
		public static readonly int _BlitScaleBias; //Field offset: 0x8
		public static readonly int _BlitScaleBiasRt; //Field offset: 0xC
		public static readonly int _SourceResolution; //Field offset: 0x10
		public static readonly int _BlitMipLevel; //Field offset: 0x14
		public static readonly int _BlitTexArraySlice; //Field offset: 0x18
		public static readonly int _BlitTextureSize; //Field offset: 0x1C
		public static readonly int _BlitPaddingSize; //Field offset: 0x20
		public static readonly int _BlitDecodeInstructions; //Field offset: 0x24
		public static readonly int _InputDepth; //Field offset: 0x28
		public static readonly int _InputDepthXR; //Field offset: 0x2C
		public static readonly int _InputDepthXRMS; //Field offset: 0x30

		private static BlitShaderIDs() { }

	}

	private enum BlitShaderPassNames : int
	{
		Nearest = null,
		Bilinear = null,
		NearestQuad = null,
		BilinearQuad = null,
		NearestQuadPadding = null,
		BilinearQuadPadding = null,
		NearestQuadPaddingRepeat = null,
		BilinearQuadPaddingRepeat = null,
		BilinearQuadPaddingOctahedral = null,
		NearestQuadPaddingAlphaBlend = null,
		BilinearQuadPaddingAlphaBlend = null,
		NearestQuadPaddingAlphaBlendRepeat = null,
		BilinearQuadPaddingAlphaBlendRepeat = null,
		BilinearQuadPaddingAlphaBlendOctahedral = null,
		CubeToOctahedral = null,
		CubeToOctahedralLuminance = null,
		CubeToOctahedralAlpha = null,
		CubeToOctahedralRed = null,
		BilinearQuadLuminance = null,
		BilinearQuadAlpha = null,
		BilinearQuadRed = null,
		NearestCubeToOctahedralPadding = null,
		BilinearCubeToOctahedralPadding = null,
		NearestQuadPaddingOctahedral = null,
		NearestQuadPaddingAlphaBlendOctahedral = null,
	}

	private enum BlitType : int
	{
		Default = null,
		CubeTo2DOctahedral = null,
		SingleChannel = null,
		CubeTo2DOctahedralSingleChannel = null,
	}

	private static Material s_Copy; //Field offset: 0x0
	private static Material s_Blit; //Field offset: 0x8
	private static Material s_BlitTexArray; //Field offset: 0x10
	private static Material s_BlitTexArraySingleSlice; //Field offset: 0x18
	private static Material s_BlitColorAndDepth; //Field offset: 0x20
	private static MaterialPropertyBlock s_PropertyBlock; //Field offset: 0x28
	private static Mesh s_TriangleMesh; //Field offset: 0x30
	private static Mesh s_QuadMesh; //Field offset: 0x38
	private static LocalKeyword s_DecodeHdrKeyword; //Field offset: 0x40
	private static LocalKeyword s_ResolveDepthMSAA2X; //Field offset: 0x58
	private static LocalKeyword s_ResolveDepthMSAA4X; //Field offset: 0x70
	private static LocalKeyword s_ResolveDepthMSAA8X; //Field offset: 0x88
	private static int[] s_BlitShaderPassIndicesMap; //Field offset: 0xA0
	private static int[] s_BlitColorAndDepthShaderPassIndicesMap; //Field offset: 0xA8

	private static Blitter() { }

	[CompilerGenerated]
	internal static Vector2[] <Initialize>g__GetFullScreenTriangleTexCoord|17_1() { }

	[CompilerGenerated]
	internal static Vector3[] <Initialize>g__GetFullScreenTriangleVertexPosition|17_0(float z) { }

	[CompilerGenerated]
	internal static Vector2[] <Initialize>g__GetQuadTexCoord|17_3() { }

	[CompilerGenerated]
	internal static Vector3[] <Initialize>g__GetQuadVertexPosition|17_2(float z) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = null, bool bilinear = null) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Material material, int pass) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Vector4 scaleBias, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, Material material, int pass) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, Material material, int pass) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Vector4 scaleBias, float mipLevel = null, bool bilinear = null) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Rect destViewport, float mipLevel = null, bool bilinear = null) { }

	public static void BlitCameraTexture2D(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = null, bool bilinear = null) { }

	public static void BlitColorAndDepth(RasterCommandBuffer cmd, Texture sourceColor, RenderTexture sourceDepth, Vector4 scaleBias, float mipLevel, bool blitDepth) { }

	public static void BlitColorAndDepth(CommandBuffer cmd, Texture sourceColor, RenderTexture sourceDepth, Vector4 scaleBias, float mipLevel, bool blitDepth) { }

	public static void BlitCubeToOctahedral2DQuad(CommandBuffer cmd, Texture source, Vector4 scaleBiasRT, int mipLevelTex) { }

	public static void BlitCubeToOctahedral2DQuadSingleChannel(CommandBuffer cmd, Texture source, Vector4 scaleBiasRT, int mipLevelTex) { }

	public static void BlitCubeToOctahedral2DQuadWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels, Nullable<Vector4> decodeInstructions = null) { }

	public static void BlitDepth(CommandBuffer cmd, RenderTexture sourceDepth, Vector4 scaleBias, float mipLevel) { }

	public static void BlitOctahedralWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	public static void BlitOctahedralWithPaddingMultiply(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	public static void BlitQuad(CommandBuffer cmd, Texture source, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear) { }

	public static void BlitQuadSingleChannel(CommandBuffer cmd, Texture source, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex) { }

	public static void BlitQuadWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	public static void BlitQuadWithPaddingMultiply(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	public static void BlitTexture(RasterCommandBuffer cmd, Vector4 scaleBias, Material material, int pass) { }

	public static void BlitTexture(CommandBuffer cmd, Vector4 scaleBias, Material material, int pass) { }

	public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, Material material, int pass) { }

	public static void BlitTexture(RasterCommandBuffer cmd, RenderTargetIdentifier source, Vector4 scaleBias, Material material, int pass) { }

	public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, Vector4 scaleBias, Material material, int pass) { }

	public static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass) { }

	public static void BlitTexture(UnsafeCommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass) { }

	public static void BlitTexture(RasterCommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass) { }

	public static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	public static void BlitTexture(RasterCommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	internal static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass, float sourceMipLevel, int sourceDepthSlice) { }

	internal static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float sourceMipLevel, int sourceDepthSlice, bool bilinear) { }

	public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int pass) { }

	public static void BlitTexture2D(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	public static void BlitTexture2D(RasterCommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	internal static bool CanCopyMSAA() { }

	internal static bool CanCopyMSAA(bool srcBindTextureMS) { }

	public static void Cleanup() { }

	internal static void CopyTexture(RasterCommandBuffer cmd, bool isMSAA, bool force2DForXR = null) { }

	internal static void DrawQuad(CommandBuffer cmd, Material material, int shaderPass, MaterialPropertyBlock propertyBlock) { }

	internal static void DrawQuad(CommandBuffer cmd, Material material, int shaderPass) { }

	internal static void DrawQuad(RasterCommandBuffer cmd, Material material, int shaderPass, MaterialPropertyBlock propertyBlock) { }

	internal static void DrawQuadMesh(CommandBuffer cmd, Material material, int shaderPass, MaterialPropertyBlock propertyBlock) { }

	internal static void DrawTriangle(CommandBuffer cmd, Material material, int shaderPass, MaterialPropertyBlock propertyBlock) { }

	internal static void DrawTriangle(CommandBuffer cmd, Material material, int shaderPass) { }

	internal static void DrawTriangle(RasterCommandBuffer cmd, Material material, int shaderPass) { }

	public static Material GetBlitMaterial(TextureDimension dimension, bool singleSlice = null) { }

	public static void Initialize(Shader blitPS, Shader blitColorAndDepthPS) { }

}

