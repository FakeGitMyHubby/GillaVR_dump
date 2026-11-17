namespace UnityEngine.Rendering;

public static class RTHandles
{
	private static RTHandleSystem s_DefaultInstance; //Field offset: 0x0

	public static int maxHeight
	{
		 get { } //Length: 100
	}

	public static int maxWidth
	{
		 get { } //Length: 100
	}

	public static RTHandleProperties rtHandleProperties
	{
		 get { } //Length: 116
	}

	private static RTHandles() { }

	private static RTHandle Alloc(RTHandle tex) { }

	public static RTHandle Alloc(RenderTargetIdentifier tex, string name) { }

	public static RTHandle Alloc(RenderTargetIdentifier tex) { }

	public static RTHandle Alloc(RenderTexture tex, bool transferOwnership = null) { }

	public static RTHandle Alloc(Texture tex) { }

	public static RTHandle Alloc(ScaleFunc scaleFunc, RTHandleAllocInfo info) { }

	public static RTHandle Alloc(ScaleFunc scaleFunc, in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	public static RTHandle Alloc(ScaleFunc scaleFunc, GraphicsFormat format, int slices = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public static RTHandle Alloc(Vector2 scaleFactor, RTHandleAllocInfo info) { }

	public static RTHandle Alloc(Vector2 scaleFactor, in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	public static RTHandle Alloc(Vector2 scaleFactor, GraphicsFormat format, int slices = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public static RTHandle Alloc(ScaleFunc scaleFunc, int slices = null, DepthBits depthBufferBits = null, GraphicsFormat colorFormat = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public static RTHandle Alloc(in RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	public static RTHandle Alloc(int width, int height, RTHandleAllocInfo info) { }

	public static RTHandle Alloc(int width, int height, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = null, int slices = null, DepthBits depthBufferBits = null, GraphicsFormat colorFormat = null, FilterMode filterMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public static RTHandle Alloc(int width, int height, GraphicsFormat format, int slices = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public static RTHandle Alloc(int width, int height, int slices = null, DepthBits depthBufferBits = null, GraphicsFormat colorFormat = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public static RTHandle Alloc(Vector2 scaleFactor, int slices = null, DepthBits depthBufferBits = null, GraphicsFormat colorFormat = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public static Vector2Int CalculateDimensions(Vector2 scaleFactor) { }

	public static Vector2Int CalculateDimensions(ScaleFunc scaleFunc) { }

	public static Vector2 CalculateRatioAgainstMaxSize(int width, int height) { }

	public static int get_maxHeight() { }

	public static int get_maxWidth() { }

	public static RTHandleProperties get_rtHandleProperties() { }

	internal static GraphicsFormat GetFormat(GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat) { }

	internal static RTHandleAllocInfo GetRTHandleAllocInfo(in RenderTextureDescriptor desc, FilterMode filterMode, TextureWrapMode wrapMode, int anisoLevel, float mipMapBias, string name) { }

	public static void Initialize(int width, int height) { }

	[Obsolete("useLegacyDynamicResControl is deprecated. Please use SetHardwareDynamicResolutionState() instead. #from(2023.3)")]
	public static void Initialize(int width, int height, bool useLegacyDynamicResControl = null) { }

	public static void Release(RTHandle rth) { }

	public static void ResetReferenceSize(int width, int height) { }

	public static void SetHardwareDynamicResolutionState(bool hwDynamicResRequested) { }

	public static void SetReferenceSize(int width, int height) { }

}

