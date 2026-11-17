namespace UnityEngine.Rendering.Universal;

public sealed class UniversalRenderPipeline : RenderPipeline
{
	internal static class CameraMetadataCache
	{
		private struct Item
		{
			public ContextItem storage; //Field offset: 0x0
			public int requestVersion; //Field offset: 0x8
			public int writeVersion; //Field offset: 0xC

			public void Reset() { }

		}

		private static readonly Dictionary<EntityId, CameraMetadataCacheEntry> s_MetadataCache; //Field offset: 0x0

		private static CameraMetadataCache() { }

		public static CameraMetadataCacheEntry GetCached(Camera camera) { }

		private static void RemoveDeletedCameras() { }

	}

	[IsReadOnly]
	private struct CameraRenderingScope : T
	{
		private static readonly ProfilingSampler beginCameraRenderingSampler; //Field offset: 0x0
		private static readonly ProfilingSampler endCameraRenderingSampler; //Field offset: 0x8
		private readonly ScriptableRenderContext m_Context; //Field offset: 0x0
		private readonly Camera m_Camera; //Field offset: 0x8

		private static CameraRenderingScope() { }

		public CameraRenderingScope(ScriptableRenderContext context, Camera camera) { }

		public void Dispose() { }

	}

	[IsReadOnly]
	private struct ContextRenderingScope : AlignOfHelper<MeshChunk>
	{
		private static readonly ProfilingSampler beginContextRenderingSampler; //Field offset: 0x0
		private static readonly ProfilingSampler endContextRenderingSampler; //Field offset: 0x8
		private readonly ScriptableRenderContext m_Context; //Field offset: 0x0
		private readonly List<Camera> m_Cameras; //Field offset: 0x8

		private static ContextRenderingScope() { }

		public ContextRenderingScope(ScriptableRenderContext context, List<Camera> cameras) { }

		public void Dispose() { }

	}

	public static class Pipeline
	{
		public class CameraMetadataCacheEntry
		{
			public ProfilingSampler sampler; //Field offset: 0x10

			public CameraMetadataCacheEntry() { }

		}

		public static class Renderer
		{
			private const string k_Name = null; //Field offset: 0x0
			public static readonly ProfilingSampler setupCullingParameters; //Field offset: 0x0

			private static Renderer() { }

		}

		private const string k_Name = null; //Field offset: 0x0
		public static readonly ProfilingSampler initializeCameraData; //Field offset: 0x0
		public static readonly ProfilingSampler initializeStackedCameraData; //Field offset: 0x8
		public static readonly ProfilingSampler initializeAdditionalCameraData; //Field offset: 0x10
		public static readonly ProfilingSampler initializeRenderingData; //Field offset: 0x18
		public static readonly ProfilingSampler initializeShadowData; //Field offset: 0x20
		public static readonly ProfilingSampler initializeLightData; //Field offset: 0x28
		public static readonly ProfilingSampler buildAdditionalLightsShadowAtlasLayout; //Field offset: 0x30
		public static readonly ProfilingSampler getPerObjectLightFlags; //Field offset: 0x38
		public static readonly ProfilingSampler getMainLightIndex; //Field offset: 0x40
		public static readonly ProfilingSampler setupPerFrameShaderConstants; //Field offset: 0x48
		public static readonly ProfilingSampler setupPerCameraShaderConstants; //Field offset: 0x50

		private static Pipeline() { }

	}

	internal static class Profiling
	{
		public static class Context
		{
			private const string k_Name = null; //Field offset: 0x0
			public static readonly ProfilingSampler submit; //Field offset: 0x0

			private static Context() { }

		}


	}

	public class SingleCameraRequest
	{
		public RenderTexture destination; //Field offset: 0x10
		public int mipLevel; //Field offset: 0x18
		public CubemapFace face; //Field offset: 0x1C
		public int slice; //Field offset: 0x20

		public SingleCameraRequest() { }

	}

	public const string k_ShaderTagName = null; //Field offset: 0x0
	internal const string k_UpscalerName_Auto = null; //Field offset: 0x0
	internal const string k_UpscalerName_Point = null; //Field offset: 0x0
	internal const string k_UpscalerName_Linear = null; //Field offset: 0x0
	internal const string k_UpscalerName_FSR1 = null; //Field offset: 0x0
	internal const string k_UpscalerName_STP = null; //Field offset: 0x0
	internal static readonly int k_UpscalerHash_Point; //Field offset: 0x0
	internal const int k_DefaultRenderingLayerMask = null; //Field offset: 0x0
	internal static readonly int k_UpscalerHash_Linear; //Field offset: 0x4
	internal static readonly int k_UpscalerHash_FSR1; //Field offset: 0x8
	internal static readonly int k_UpscalerHash_STP; //Field offset: 0xC
	internal static RenderGraph s_RenderGraph; //Field offset: 0x10
	internal static RTHandleResourcePool s_RTHandlePool; //Field offset: 0x18
	internal static bool requireOffscreenUICoverPrepass; //Field offset: 0x20
	internal static bool offscreenUIRenderedInCurrentFrame; //Field offset: 0x21
	[CompilerGenerated]
	private static bool <canOptimizeScreenMSAASamples>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private static int <startFrameScreenMSAASamples>k__BackingField; //Field offset: 0x24
	private static LODParameters cachedLODParameters; //Field offset: 0x28
	private static Vector4 k_DefaultLightPosition; //Field offset: 0x44
	private static Vector4 k_DefaultLightColor; //Field offset: 0x54
	private static Vector4 k_DefaultLightAttenuation; //Field offset: 0x64
	private static Vector4 k_DefaultLightSpotDirection; //Field offset: 0x74
	private static Vector4 k_DefaultLightsProbeChannel; //Field offset: 0x84
	private static List<Vector4> m_ShadowBiasData; //Field offset: 0x98
	private static List<int> m_ShadowResolutionData; //Field offset: 0xA0
	private static RequestLightsDelegate lightsDelegate; //Field offset: 0xA8
	private readonly DebugDisplaySettingsUI m_DebugDisplaySettingsUI; //Field offset: 0x18
	private UniversalRenderPipelineGlobalSettings m_GlobalSettings; //Field offset: 0x20
	[CompilerGenerated]
	private UniversalRenderPipelineRuntimeTextures <runtimeTextures>k__BackingField; //Field offset: 0x28
	internal bool apvIsEnabled; //Field offset: 0x30
	private readonly UniversalRenderPipelineAsset pipelineAsset; //Field offset: 0x38
	internal bool enableHDROutputOnce; //Field offset: 0x40
	internal bool warnedRuntimeSwitchHDROutputToSDROutput; //Field offset: 0x41
	private Comparison<Camera> cameraComparison; //Field offset: 0x48

	public static UniversalRenderPipelineAsset asset
	{
		 get { } //Length: 160
	}

	internal static bool canOptimizeScreenMSAASamples
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public override RenderPipelineGlobalSettings defaultSettings
	{
		 get { } //Length: 8
	}

	internal static int lightsPerTile
	{
		 get { } //Length: 100
	}

	public static int maxNumIterationsEnclosingSphere
	{
		 get { } //Length: 8
	}

	public static int maxPerObjectLights
	{
		 get { } //Length: 8
	}

	public static float maxRenderScale
	{
		 get { } //Length: 8
	}

	public static float maxShadowBias
	{
		 get { } //Length: 8
	}

	internal static int maxTileWords
	{
		 get { } //Length: 96
	}

	public static int maxVisibleAdditionalLights
	{
		 get { } //Length: 220
	}

	internal static int maxVisibleReflectionProbes
	{
		 get { } //Length: 136
	}

	internal static int maxZBinWords
	{
		 get { } //Length: 8
	}

	public static float minRenderScale
	{
		 get { } //Length: 12
	}

	internal UniversalRenderPipelineRuntimeTextures runtimeTextures
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal static int startFrameScreenMSAASamples
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	private static UniversalRenderPipeline() { }

	public UniversalRenderPipeline(UniversalRenderPipelineAsset asset) { }

	private static void AdjustUIOverlayOwnership(int cameraCount) { }

	private static void ApplyAdaptivePerformance(ContextContainer frameData) { }

	private static void ApplyAdaptivePerformance(UniversalCameraData cameraData) { }

	private static void ApplyTaaRenderingDebugOverrides(ref Settings taaSettings) { }

	private static AdditionalLightsShadowAtlasLayout BuildAdditionalLightsShadowAtlasLayout(UniversalLightData lightData, UniversalShadowData shadowData, UniversalCameraData cameraData) { }

	private static void CheckAndApplyDebugSettings(ref RenderingData renderingData) { }

	private static bool CheckPostProcessForDepth() { }

	private static bool CheckPostProcessForDepth(UniversalCameraData cameraData) { }

	private static UniversalCameraData CreateCameraData(ContextContainer frameData, Camera camera, UniversalAdditionalCameraData additionalCameraData) { }

	private static CullContextData CreateCullContextData(ContextContainer frameData, ScriptableRenderContext context) { }

	private static UniversalLightData CreateLightData(ContextContainer frameData, UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights, Nullable<RenderingMode> renderingMode) { }

	private static UniversalPostProcessingData CreatePostProcessingData(ContextContainer frameData, UniversalRenderPipelineAsset settings) { }

	private static UniversalRenderingData CreateRenderingData(ContextContainer frameData, UniversalRenderPipelineAsset settings, CommandBuffer cmd, Nullable<RenderingMode> renderingMode, ScriptableRenderer renderer) { }

	internal static RenderTextureDescriptor CreateRenderTextureDescriptor(Camera camera, UniversalCameraData cameraData, bool isHdrEnabled, HDRColorBufferPrecision requestHDRColorBufferPrecision, int msaaSamples, bool needsAlpha) { }

	private static void CreateShadowAtlasAndCullShadowCasters(UniversalLightData lightData, UniversalShadowData shadowData, UniversalCameraData cameraData, ref CullingResults cullResults, ref ScriptableRenderContext context) { }

	private static UniversalShadowData CreateShadowData(ContextContainer frameData, UniversalRenderPipelineAsset urpAsset, Nullable<RenderingMode> renderingMode) { }

	private static UniversalResourceData CreateUniversalResourceData(ContextContainer frameData) { }

	protected override void Dispose(bool disposing) { }

	private void DisposeAdditionalCameraData() { }

	public static UniversalRenderPipelineAsset get_asset() { }

	[CompilerGenerated]
	internal static bool get_canOptimizeScreenMSAASamples() { }

	public override RenderPipelineGlobalSettings get_defaultSettings() { }

	internal static int get_lightsPerTile() { }

	public static int get_maxNumIterationsEnclosingSphere() { }

	public static int get_maxPerObjectLights() { }

	public static float get_maxRenderScale() { }

	public static float get_maxShadowBias() { }

	internal static int get_maxTileWords() { }

	public static int get_maxVisibleAdditionalLights() { }

	internal static int get_maxVisibleReflectionProbes() { }

	internal static int get_maxZBinWords() { }

	public static float get_minRenderScale() { }

	[CompilerGenerated]
	internal UniversalRenderPipelineRuntimeTextures get_runtimeTextures() { }

	[CompilerGenerated]
	internal static int get_startFrameScreenMSAASamples() { }

	private static int GetBrightestDirectionalLightIndex(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights) { }

	internal static void GetHDROutputGradingParameters(Tonemapping tonemapping, out Vector4 hdrOutputParameters) { }

	internal static void GetHDROutputLuminanceParameters(HDRDisplayInformation hdrDisplayInformation, ColorGamut hdrDisplayColorGamut, Tonemapping tonemapping, out Vector4 hdrOutputParameters) { }

	private int GetLastBaseCameraIndex(List<Camera> cameras) { }

	public static void GetLightAttenuationAndSpotDirection(LightType lightType, float lightRange, Matrix4x4 lightLocalToWorldMatrix, float spotAngle, Nullable<float> innerSpotAngle, out Vector4 lightAttenuation, out Vector4 lightSpotDir) { }

	private static Vector3 GetMainLightCascadeSplit(int mainLightShadowCascadesCount, UniversalRenderPipelineAsset urpAsset) { }

	private static int GetMainLightIndex(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights) { }

	private static PerObjectData GetPerObjectLightFlags(UniversalLightData universalLightData, UniversalRenderPipelineAsset settings, Nullable<RenderingMode> renderingMode) { }

	internal static void GetPunctualLightDistanceAttenuation(float lightRange, ref Vector4 lightAttenuation) { }

	private static ScriptableRenderer GetRenderer(Camera camera, UniversalAdditionalCameraData additionalCameraData) { }

	internal static void GetSpotAngleAttenuation(float spotAngle, Nullable<float> innerSpotAngle, ref Vector4 lightAttenuation) { }

	internal static void GetSpotDirection(ref Matrix4x4 lightLocalToWorldMatrix, out Vector4 lightSpotDir) { }

	internal static bool HDROutputForAnyDisplayIsActive() { }

	internal static bool HDROutputForMainDisplayIsActive() { }

	private static void InitializeAdditionalCameraData(Camera camera, UniversalAdditionalCameraData additionalCameraData, bool resolveFinalTarget, bool isLastBaseCamera, UniversalCameraData cameraData) { }

	public static void InitializeLightConstants_Common(NativeArray<VisibleLight> lights, int lightIndex, out Vector4 lightPos, out Vector4 lightColor, out Vector4 lightAttenuation, out Vector4 lightSpotDir, out Vector4 lightOcclusionProbeChannel) { }

	private static void InitializeMainLightShadowResolution(UniversalShadowData shadowData) { }

	internal static void InitializeScaledDimensions(Camera camera, UniversalCameraData cameraData) { }

	private static void InitializeStackedCameraData(Camera baseCamera, UniversalAdditionalCameraData baseAdditionalCameraData, UniversalCameraData cameraData) { }

	public static bool IsGameCamera(Camera camera) { }

	protected override bool IsRenderRequestSupported(Camera camera, RequestData data) { }

	internal static GraphicsFormat MakeRenderTextureGraphicsFormat(bool isHdrEnabled, HDRColorBufferPrecision requestHDRColorBufferPrecision, bool needsAlpha) { }

	internal static GraphicsFormat MakeUnormRenderTextureGraphicsFormat() { }

	protected override void ProcessRenderRequests(ScriptableRenderContext context, Camera camera, RequestData renderRequest) { }

	private static void RecordAndExecuteRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context, ScriptableRenderer renderer, CommandBuffer cmd, Camera camera) { }

	protected override void Render(ScriptableRenderContext renderContext, List<Camera> cameras) { }

	private static void RenderCameraStack(ScriptableRenderContext context, Camera baseCamera, bool isLastBaseCamera) { }

	[Obsolete("RenderSingleCamera is obsolete, please use RenderPipeline.SubmitRenderRequest with UniversalRenderer.SingleCameraRequest as RequestData type. #from(2023.1)")]
	public static void RenderSingleCamera(ScriptableRenderContext context, Camera camera) { }

	private static void RenderSingleCamera(ScriptableRenderContext context, UniversalCameraData cameraData) { }

	internal static void RenderSingleCameraInternal(ScriptableRenderContext context, Camera camera, bool isLastBaseCamera = null) { }

	internal static void RenderSingleCameraInternal(ScriptableRenderContext context, Camera camera, ref UniversalAdditionalCameraData additionalCameraData, bool isLastBaseCamera = null) { }

	private static ImageUpscalingFilter ResolveUpscalingFilterSelection(Vector2 imageSize, float renderScale, UpscalingFilterSelection selection) { }

	[CompilerGenerated]
	private static void set_canOptimizeScreenMSAASamples(bool value) { }

	[CompilerGenerated]
	private void set_runtimeTextures(UniversalRenderPipelineRuntimeTextures value) { }

	[CompilerGenerated]
	private static void set_startFrameScreenMSAASamples(int value) { }

	private void SetHDRState(List<Camera> cameras) { }

	private static void SetSupportedRenderingFeatures(UniversalRenderPipelineAsset pipelineAsset) { }

	private static void SetupPerCameraShaderConstants(CommandBuffer cmd) { }

	private void SetupPerFrameShaderConstants() { }

	private static void SetupScreenMSAASamplesState(int cameraCount) { }

	private void SortCameras(List<Camera> cameras) { }

	public override string ToString() { }

	private static bool TryGetCullingParameters(UniversalCameraData cameraData, out ScriptableCullingParameters cullingParams) { }

	private static void UpdateCameraData(UniversalCameraData baseCameraData, in XRPass xr) { }

	private static void UpdateCameraStereoMatrices(Camera camera, XRPass xr) { }

	private static void UpdateOffscreenUIRendering(UniversalCameraData cameraData, bool finalOutputHDR) { }

	private static void UpdateTemporalAAData(UniversalCameraData cameraData, UniversalAdditionalCameraData additionalCameraData) { }

	private static void UpdateTemporalAATargets(UniversalCameraData cameraData) { }

	private static void UpdateVolumeFramework(Camera camera, UniversalAdditionalCameraData additionalCameraData) { }

}

