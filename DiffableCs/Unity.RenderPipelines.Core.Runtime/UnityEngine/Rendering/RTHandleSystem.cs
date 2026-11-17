namespace UnityEngine.Rendering;

public class RTHandleSystem : T8
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"identifier", "size"})]
		public static Comparison<ValueTuple<TextureIdentifier, Vector2Int>> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <RelayoutEntries>b__33_0(ValueTuple<TextureIdentifier, Vector2Int> c1, ValueTuple<TextureIdentifier, Vector2Int> c2) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ScaleFunc <>9__32_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Vector2Int <Alloc>b__32_0(Vector2Int refSize) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		public Vector2 scaleFactor; //Field offset: 0x10

		public <>c__DisplayClass37_0() { }

		internal Vector2Int <Alloc>b__0(Vector2Int refSize) { }

	}

	internal enum ResizeMode : int
	{
		Auto = null,
		OnDemand = null,
	}

	private bool m_HardwareDynamicResRequested; //Field offset: 0x10
	private HashSet<RTHandle> m_AutoSizedRTs; //Field offset: 0x18
	private RTHandle[] m_AutoSizedRTsArray; //Field offset: 0x20
	private HashSet<RTHandle> m_ResizeOnDemandRTs; //Field offset: 0x28
	private RTHandleProperties m_RTHandleProperties; //Field offset: 0x30
	private int m_MaxWidths; //Field offset: 0x60
	private int m_MaxHeights; //Field offset: 0x64

	public RTHandleProperties rtHandleProperties
	{
		 get { } //Length: 20
	}

	public RTHandleSystem() { }

	public RTHandle Alloc(int width, int height, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = null, int slices = null, DepthBits depthBufferBits = null, GraphicsFormat colorFormat = null, FilterMode filterMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public RTHandle Alloc(int width, int height, RTHandleAllocInfo info) { }

	public RTHandle Alloc(int width, int height, GraphicsFormat format, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = null, int slices = null, FilterMode filterMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public RTHandle Alloc(int width, int height, GraphicsFormat format, int slices = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public RTHandle Alloc(int width, int height, int slices = null, DepthBits depthBufferBits = null, GraphicsFormat colorFormat = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public RTHandle Alloc(Vector2 scaleFactor, RTHandleAllocInfo info) { }

	public RTHandle Alloc(ScaleFunc scaleFunc, int slices = null, DepthBits depthBufferBits = null, GraphicsFormat colorFormat = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public RTHandle Alloc(Vector2 scaleFactor, GraphicsFormat format, int slices = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public RTHandle Alloc(ScaleFunc scaleFunc, GraphicsFormat format, int slices = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public RTHandle Alloc(ScaleFunc scaleFunc, RTHandleAllocInfo info) { }

	public RTHandle Alloc(Vector2 scaleFactor, int slices = null, DepthBits depthBufferBits = null, GraphicsFormat colorFormat = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, TextureDimension dimension = null, bool enableRandomWrite = null, bool useMipMap = null, bool autoGenerateMips = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, MSAASamples msaaSamples = null, bool bindTextureMS = null, bool useDynamicScale = null, bool useDynamicScaleExplicit = null, RenderTextureMemoryless memoryless = null, VRTextureUsage vrUsage = null, string name = null) { }

	public RTHandle Alloc(RenderTexture texture, bool transferOwnership = null) { }

	public RTHandle Alloc(Texture texture) { }

	public RTHandle Alloc(RenderTargetIdentifier texture) { }

	public RTHandle Alloc(RenderTargetIdentifier texture, string name) { }

	private static RTHandle Alloc(RTHandle tex) { }

	internal RTHandle AllocAutoSizedRenderTexture(int width, int height, int slices, GraphicsFormat format, FilterMode filterMode, TextureWrapMode wrapMode, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, bool useDynamicScaleExplicit, RenderTextureMemoryless memoryless, VRTextureUsage vrUsage, bool enableShadingRate, string name) { }

	internal RTHandle AllocAutoSizedRenderTexture(int width, int height, RTHandleAllocInfo info) { }

	public Vector2Int CalculateDimensions(ScaleFunc scaleFunc) { }

	public Vector2Int CalculateDimensions(Vector2 scaleFactor) { }

	private static Vector2Int CalculateDimensions(Vector2 scaleFactor, Vector2Int size) { }

	internal Vector2 CalculateRatioAgainstMaxSize(in Vector2Int viewportSize) { }

	private RenderTexture CreateRenderTexture(int width, int height, GraphicsFormat format, int slices, FilterMode filterMode, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, bool useDynamicScaleExplicit, RenderTextureMemoryless memoryless, VRTextureUsage vrUsage, bool enableShadingRate, string name) { }

	private void DemandResize(RTHandle rth) { }

	private void Dispose(bool disposing) { }

	public void Dispose() { }

	internal string DumpRTInfo() { }

	public RTHandleProperties get_rtHandleProperties() { }

	public int GetMaxHeight() { }

	public int GetMaxWidth() { }

	private GraphicsFormat GetStencilFormat(GraphicsFormat depthStencilFormat) { }

	[Obsolete("useLegacyDynamicResControl is deprecated. Please use SetHardwareDynamicResolutionState() instead. #from(2023.3)")]
	public void Initialize(int width, int height, bool useLegacyDynamicResControl = null) { }

	public void Initialize(int width, int height) { }

	public void Release(RTHandle rth) { }

	internal void Remove(RTHandle rth) { }

	public void ResetReferenceSize(int width, int height) { }

	private void Resize(int width, int height, bool sizeChanged) { }

	public void SetHardwareDynamicResolutionState(bool enableHWDynamicRes) { }

	public void SetReferenceSize(int width, int height, bool reset) { }

	public void SetReferenceSize(int width, int height) { }

	internal void SwitchResizeMode(RTHandle rth, ResizeMode mode) { }

}

