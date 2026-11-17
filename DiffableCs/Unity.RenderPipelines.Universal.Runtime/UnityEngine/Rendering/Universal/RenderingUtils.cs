namespace UnityEngine.Rendering.Universal;

public static class RenderingUtils
{
	private static List<ShaderTagId> m_LegacyShaderPassNames; //Field offset: 0x0
	private static AttachmentDescriptor s_EmptyAttachment; //Field offset: 0x8
	private static Mesh s_FullscreenMesh; //Field offset: 0x80
	private static Material s_ErrorMaterial; //Field offset: 0x88
	private static ShaderTagId[] s_ShaderTagValues; //Field offset: 0x90
	private static RenderStateBlock[] s_RenderStateBlocks; //Field offset: 0x98
	private static Dictionary<RenderTextureFormat, bool> m_RenderTextureFormatSupport; //Field offset: 0xA0

	internal static AttachmentDescriptor emptyAttachment
	{
		 get { } //Length: 100
	}

	private static Material errorMaterial
	{
		 get { } //Length: 408
	}

	[Obsolete("Use Blitter.BlitCameraTexture instead of CommandBuffer.DrawMesh(fullscreenMesh, ...). #from(2022.2)")]
	public static Mesh fullscreenMesh
	{
		 get { } //Length: 1484
	}

	internal static bool useStructuredBuffer
	{
		 get { } //Length: 8
	}

	private static RenderingUtils() { }

	internal static void AddStaleResourceToPoolOrRelease(TextureDesc desc, RTHandle handle) { }

	internal static void ClearSystemInfoCache() { }

	internal static Matrix4x4 ComputeInverseViewProjectionMatrix(TextureUVOrigin textureUVOrigin, UniversalCameraData cameraData) { }

	public static DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, SortingCriteria sortingCriteria) { }

	public static DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria) { }

	public static DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, SortingCriteria sortingCriteria) { }

	public static DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	internal static void CreateRendererListObjectsWithError(RenderGraph renderGraph, ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags, ref RendererListHandle rl) { }

	internal static void CreateRendererListWithRenderStateBlock(RenderGraph renderGraph, ref CullingResults cullResults, DrawingSettings ds, FilteringSettings fs, RenderStateBlock rsb, ref RendererListHandle rl) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	internal static void CreateRendererParamsObjectsWithError(ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags, ref RendererListParams param) { }

	internal static RTHandleAllocInfo CreateRTHandleAllocInfo(in RenderTextureDescriptor descriptor, FilterMode filterMode, TextureWrapMode wrapMode, int anisoLevel, float mipMapBias, string name) { }

	internal static RTHandleAllocInfo CreateRTHandleAllocInfo(in TextureDesc descriptor, string name) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	internal static void DrawRendererListObjectsWithError(RasterCommandBuffer cmd, ref RendererList rl) { }

	internal static AttachmentDescriptor get_emptyAttachment() { }

	private static Material get_errorMaterial() { }

	public static Mesh get_fullscreenMesh() { }

	internal static bool get_useStructuredBuffer() { }

	internal static TextureUVOrigin GetBackBufferUVOrientation(UniversalCameraData cameraData) { }

	internal static TextureUVOrigin GetCameraTargetsUVOrientation(UniversalCameraData cameraData) { }

	internal static Vector4 GetFinalBlitScaleBias(in RasterGraphContext renderGraphContext, in TextureHandle source, in TextureHandle destination) { }

	private static TextureUVOrigin GetRealBackBufferUVOrientation() { }

	internal static bool IsCompatibleWithTileOnlyMode(ScriptableRenderPassInput requirements, RenderPassEvent renderPassEvent) { }

	internal static bool IsHandleYFlipped(in RasterGraphContext renderGraphContext, in TextureHandle textureHandle) { }

	internal static bool MultisampleDepthResolveSupported() { }

	public static bool ReAllocateHandleIfNeeded(ref RTHandle handle, ScaleFunc scaleFunc, in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	public static bool ReAllocateHandleIfNeeded(ref RTHandle handle, Vector2 scaleFactor, in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	public static bool ReAllocateHandleIfNeeded(ref RTHandle handle, in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	public static bool ReAllocateHandleIfNeeded(ref RTHandle handle, TextureDesc descriptor, string name) { }

	[Obsolete("This method will be removed in a future release. Please use ReAllocateHandleIfNeeded instead. #from(2023.3)")]
	public static bool ReAllocateIfNeeded(ref RTHandle handle, ScaleFunc scaleFunc, in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	[Obsolete("This method will be removed in a future release. Please use ReAllocateHandleIfNeeded instead. #from(2023.3)")]
	public static bool ReAllocateIfNeeded(ref RTHandle handle, Vector2 scaleFactor, in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	[Obsolete("This method will be removed in a future release. Please use ReAllocateHandleIfNeeded instead. #from(2023.3)")]
	public static bool ReAllocateIfNeeded(ref RTHandle handle, in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	internal static bool RTHandleNeedsReAlloc(RTHandle handle, in TextureDesc descriptor, bool scaled) { }

	public static bool SetMaxRTHandlePoolCapacity(int capacity) { }

	internal static void SetScaleBiasRt(RasterCommandBuffer cmd, in UniversalCameraData cameraData, RTHandle rTHandle) { }

	internal static void SetupOffscreenUIViewportParams(Material material, ref Rect pixelRect, bool isRenderToBackBufferTarget) { }

	public static void SetViewAndProjectionMatrices(RasterCommandBuffer cmd, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, bool setInverseMatrices) { }

	public static void SetViewAndProjectionMatrices(CommandBuffer cmd, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, bool setInverseMatrices) { }

	internal static bool ShouldDepthAttachmentBindMS() { }

	[Obsolete("Use SystemInfo.IsFormatSupported instead. #from(2023.2)")]
	public static bool SupportsGraphicsFormat(GraphicsFormat format, FormatUsage usage) { }

	internal static bool SupportsLightLayers(GraphicsDeviceType type) { }

	public static bool SupportsRenderTextureFormat(RenderTextureFormat format) { }

}

