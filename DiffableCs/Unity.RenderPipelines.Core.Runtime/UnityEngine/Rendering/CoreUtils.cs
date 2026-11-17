namespace UnityEngine.Rendering;

public static class CoreUtils
{
	private class CameraEntry
	{
		internal HashSet<Action<RenderTargetIdentifier, CommandBuffer>> actions; //Field offset: 0x10
		internal IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> cachedEnumerator; //Field offset: 0x18

		public CameraEntry() { }

	}

	public static class Sections
	{
		public const int section1 = null; //Field offset: 0x0
		public const int section2 = null; //Field offset: 0x0
		public const int section3 = null; //Field offset: 0x0
		public const int section4 = null; //Field offset: 0x0
		public const int section5 = null; //Field offset: 0x0
		public const int section6 = null; //Field offset: 0x0
		public const int section7 = null; //Field offset: 0x0
		public const int section8 = null; //Field offset: 0x0

	}

	public static readonly Vector3[] lookAtList; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead. #from(2021.2)")]
	public const int gameObjectMenuPriority = null; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead. #from(2021.2)")]
	public const int assetCreateMenuPriority2 = null; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead. #from(2021.2)")]
	public const int assetCreateMenuPriority1 = null; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead. #from(2021.2)")]
	public const int editMenuPriority4 = null; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead. #from(2021.2)")]
	public const int assetCreateMenuPriority3 = null; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead. #from(2021.2)")]
	public const int editMenuPriority2 = null; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead. #from(2021.2)")]
	public const int editMenuPriority1 = null; //Field offset: 0x0
	private const string obsoletePriorityMessage = null; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead. #from(2021.2)")]
	public const int editMenuPriority3 = null; //Field offset: 0x0
	public static readonly Vector3[] upVectorList; //Field offset: 0x8
	private static Cubemap m_BlackCubeTexture; //Field offset: 0x10
	private static Cubemap m_MagentaCubeTexture; //Field offset: 0x18
	private static CubemapArray m_MagentaCubeTextureArray; //Field offset: 0x20
	private static Cubemap m_WhiteCubeTexture; //Field offset: 0x28
	private static RenderTexture m_EmptyUAV; //Field offset: 0x30
	private static GraphicsBuffer m_EmptyBuffer; //Field offset: 0x38
	private static Texture3D m_BlackVolumeTexture; //Field offset: 0x40
	internal static Texture3D m_WhiteVolumeTexture; //Field offset: 0x48
	private static IEnumerable<Type> s_AssemblyTypes; //Field offset: 0x50

	public static Cubemap blackCubeTexture
	{
		 get { } //Length: 392
	}

	public static Texture3D blackVolumeTexture
	{
		 get { } //Length: 396
	}

	public static GraphicsBuffer emptyBuffer
	{
		 get { } //Length: 256
	}

	public static RenderTexture emptyUAV
	{
		 get { } //Length: 320
	}

	public static Cubemap magentaCubeTexture
	{
		 get { } //Length: 392
	}

	public static CubemapArray magentaCubeTextureArray
	{
		 get { } //Length: 468
	}

	public static Cubemap whiteCubeTexture
	{
		 get { } //Length: 392
	}

	internal static Texture3D whiteVolumeTexture
	{
		 get { } //Length: 392
	}

	private static CoreUtils() { }

	public static bool AreAnimatedMaterialsEnabled(Camera camera) { }

	public static bool ArePostProcessesEnabled(Camera camera) { }

	public static Vector3[] CalculateViewSpaceCorners(Matrix4x4 proj, float z) { }

	public static void ClearCubemap(CommandBuffer cmd, RenderTexture renderTexture, Color clearColor, bool clearMips = null) { }

	public static void ClearRenderTarget(CommandBuffer cmd, ClearFlag clearFlag, Color clearColor) { }

	public static Color ConvertLinearToActiveColorSpace(Color color) { }

	public static Color ConvertSRGBToActiveColorSpace(Color color) { }

	public static Mesh CreateCubeMesh(Vector3 min, Vector3 max) { }

	public static Material CreateEngineMaterial(Shader shader) { }

	public static Material CreateEngineMaterial(string shaderPath) { }

	public static void Destroy(Object obj) { }

	public static int DivRoundUp(int value, int divisor) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, MaterialPropertyBlock properties = null, int shaderPassId = null) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, MaterialPropertyBlock properties = null, int shaderPassId = null) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = null) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = null) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, MaterialPropertyBlock properties = null, int shaderPassId = null) { }

	public static void DrawFullScreen(RasterCommandBuffer commandBuffer, Material material, MaterialPropertyBlock properties = null, int shaderPassId = null) { }

	public static void DrawRendererList(CommandBuffer cmd, RendererList rendererList) { }

	public static void DrawRendererList(IRasterCommandBuffer cmd, RendererList rendererList) { }

	[Obsolete("Use DrawRendererList(CommandBuffer cmd, UnityEngine.Rendering.RendererList rendererList) instead. #from(6000.3) (UnityUpgradable) -> !0")]
	public static void DrawRendererList(ScriptableRenderContext renderContext, CommandBuffer cmd, RendererList rendererList) { }

	private static int FixupDepthSlice(int depthSlice, RTHandle buffer) { }

	private static int FixupDepthSlice(int depthSlice, CubemapFace cubemapFace) { }

	public static Cubemap get_blackCubeTexture() { }

	public static Texture3D get_blackVolumeTexture() { }

	public static GraphicsBuffer get_emptyBuffer() { }

	public static RenderTexture get_emptyUAV() { }

	public static Cubemap get_magentaCubeTexture() { }

	public static CubemapArray get_magentaCubeTextureArray() { }

	public static Cubemap get_whiteCubeTexture() { }

	internal static Texture3D get_whiteVolumeTexture() { }

	public static IEnumerable<Type> GetAllAssemblyTypes() { }

	public static IEnumerable<Type> GetAllTypesDerivedFrom() { }

	internal static string GetCorePath() { }

	public static DepthBits GetDefaultDepthBufferBits() { }

	public static GraphicsFormat GetDefaultDepthOnlyFormat() { }

	public static GraphicsFormat GetDefaultDepthStencilFormat() { }

	public static T GetLastEnumValue() { }

	public static int GetMipCount(int size) { }

	public static int GetMipCount(float size) { }

	public static string GetRenderTargetAutoName(int width, int height, int depth, RenderTextureFormat format, string name, bool mips = null, bool enableMSAA = null, MSAASamples msaaSamples = null) { }

	public static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, string name, bool mips = null, bool enableMSAA = null, MSAASamples msaaSamples = null) { }

	private static string GetRenderTargetAutoName(int width, int height, int depth, string format, TextureDimension dim, string name, bool mips, bool enableMSAA, MSAASamples msaaSamples, bool dynamicRes, bool dynamicResExplicit) { }

	public static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, TextureDimension dim, string name, bool mips = null, bool enableMSAA = null, MSAASamples msaaSamples = null, bool dynamicRes = null, bool dynamicResExplicit = null) { }

	public static string GetTextureAutoName(int width, int height, TextureFormat format, TextureDimension dim = null, string name = null, bool mips = null, int depth = null) { }

	private static string GetTextureAutoName(int width, int height, string format, TextureDimension dim = null, string name = null, bool mips = null, int depth = null) { }

	public static string GetTextureAutoName(int width, int height, GraphicsFormat format, TextureDimension dim = null, string name = null, bool mips = null, int depth = null) { }

	public static int GetTextureHash(Texture texture) { }

	public static bool HasFlag(T mask, T flag) { }

	public static bool IsLightOverlapDebugEnabled(Camera camera) { }

	public static bool IsSceneFilteringEnabled() { }

	public static bool IsSceneLightingDisabled(Camera camera) { }

	public static bool IsSceneViewFogEnabled(Camera camera) { }

	public static bool IsSceneViewPrefabStageContextHidden() { }

	public static bool IsScreenFullyCoveredByCameras(List<Camera> cameras) { }

	public static int PreviousPowerOfTwo(int size) { }

	public static void SafeRelease(ComputeBuffer buffer) { }

	public static void SafeRelease(GraphicsBuffer buffer) { }

	public static void SetKeyword(CommandBuffer cmd, ComputeShader cs, string keyword, bool state) { }

	public static void SetKeyword(ComputeShader cs, string keyword, bool state) { }

	public static void SetKeyword(Material material, LocalKeyword keyword, bool state) { }

	public static void SetKeyword(Material material, string keyword, bool state) { }

	public static void SetKeyword(CommandBuffer cmd, string keyword, bool state) { }

	public static void SetKeyword(BaseCommandBuffer cmd, string keyword, bool state) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag = null, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag) { }

	public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(ComputeCommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag = null, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RTHandle depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag = null) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer) { }

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = null, CubemapFace cubemapFace = null, int depthSlice = null) { }

	public static void SetShadingRateCombiner(CommandBuffer cmd, ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	public static void SetShadingRateFragmentSize(CommandBuffer cmd, ShadingRateFragmentSize baseShadingRateFragmentSize) { }

	public static void SetShadingRateImage(CommandBuffer cmd, in RenderTargetIdentifier shadingRateImage) { }

	public static void SetViewport(CommandBuffer cmd, RTHandle target) { }

	private static void SetViewportAndClear(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor) { }

	public static void Swap(ref T a, ref T b) { }

}

