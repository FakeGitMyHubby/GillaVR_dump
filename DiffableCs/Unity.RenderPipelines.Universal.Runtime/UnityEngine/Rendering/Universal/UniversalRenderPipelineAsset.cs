namespace UnityEngine.Rendering.Universal;

[ExcludeFromPreset]
public class UniversalRenderPipelineAsset : T, AlignOfHelper<BoneWeight1>, T, AlignOfHelper<BoundingSphere>, T
{
	private static class Strings
	{
		public static readonly string nullRenderer; //Field offset: 0x0
		public static readonly string notURPRenderer; //Field offset: 0x8
		public static readonly string renderingModeIncompatible; //Field offset: 0x10

		private static Strings() { }

	}

	[CategoryInfo(Name = "R: Default PostProcess Textures", Order = 1000)]
	[ElementInfo(Order = 0)]
	[HideInInspector]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	public sealed class TextureResources : T, AlignOfHelper<BatchID>
	{
		[ResourceFormattedPaths("Textures/BlueNoise16/L/LDR_LLL1_{0}.png", 0, 32, 0)]
		public Texture2D[] blueNoise16LTex; //Field offset: 0x10
		[ResourcePaths(new IL2CPP_TYPE_STRING[] {"Textures/FilmGrain/Thin01.png", "Textures/FilmGrain/Thin02.png", "Textures/FilmGrain/Medium01.png", "Textures/FilmGrain/Medium02.png", "Textures/FilmGrain/Medium03.png", "Textures/FilmGrain/Medium04.png", "Textures/FilmGrain/Medium05.png", "Textures/FilmGrain/Medium06.png", "Textures/FilmGrain/Large01.png", "Textures/FilmGrain/Large02.png"}, 0)]
		public Texture2D[] filmGrainTex; //Field offset: 0x18
		[ResourcePath("Textures/SMAA/AreaTex.tga", 0)]
		public Texture2D smaaAreaTex; //Field offset: 0x20
		[ResourcePath("Textures/SMAA/SearchTex.tga", 0)]
		public Texture2D smaaSearchTex; //Field offset: 0x28
		[HideInInspector]
		[SerializeField]
		private int m_TexturesResourcesVersion; //Field offset: 0x30

		public bool isAvailableInPlayerBuild
		{
			 get { } //Length: 8
		}

		public int version
		{
			 get { } //Length: 8
		}

		public TextureResources() { }

		public bool get_isAvailableInPlayerBuild() { }

		public int get_version() { }

	}

	public const int k_MinLutSize = null; //Field offset: 0x0
	internal const int k_ShadowCascadeMinCount = null; //Field offset: 0x0
	private const int k_LastVersion = null; //Field offset: 0x0
	internal const int k_ShadowCascadeMaxCount = null; //Field offset: 0x0
	public static readonly int AdditionalLightsDefaultShadowResolutionTierLow; //Field offset: 0x0
	public const int k_MaxLutSize = null; //Field offset: 0x0
	public static readonly int AdditionalLightsDefaultShadowResolutionTierMedium; //Field offset: 0x4
	public static readonly int AdditionalLightsDefaultShadowResolutionTierHigh; //Field offset: 0x8
	private static string[] s_Names; //Field offset: 0x10
	private static int[] s_Values; //Field offset: 0x18
	private static GraphicsFormat[][] s_LightCookieFormatList; //Field offset: 0x20
	private Shader m_DefaultShader; //Field offset: 0x20
	private ScriptableRenderer[] m_Renderers; //Field offset: 0x28
	[SerializeField]
	private int k_AssetVersion; //Field offset: 0x30
	[SerializeField]
	private int k_AssetPreviousVersion; //Field offset: 0x34
	[SerializeField]
	private RendererType m_RendererType; //Field offset: 0x38
	[EditorBrowsable(1)]
	[Obsolete("Use m_RendererDataList instead. #from(2023.1)")]
	[SerializeField]
	internal ScriptableRendererData m_RendererData; //Field offset: 0x40
	[SerializeField]
	internal ScriptableRendererData[] m_RendererDataList; //Field offset: 0x48
	[SerializeField]
	internal int m_DefaultRendererIndex; //Field offset: 0x50
	[SerializeField]
	private bool m_RequireDepthTexture; //Field offset: 0x54
	[SerializeField]
	private bool m_RequireOpaqueTexture; //Field offset: 0x55
	[SerializeField]
	private Downsampling m_OpaqueDownsampling; //Field offset: 0x58
	[SerializeField]
	private bool m_SupportsTerrainHoles; //Field offset: 0x5C
	[SerializeField]
	private bool m_SupportsHDR; //Field offset: 0x5D
	[SerializeField]
	private HDRColorBufferPrecision m_HDRColorBufferPrecision; //Field offset: 0x60
	[SerializeField]
	private MsaaQuality m_MSAA; //Field offset: 0x64
	[SerializeField]
	private float m_RenderScale; //Field offset: 0x68
	[SerializeField]
	private UpscalingFilterSelection m_UpscalingFilter; //Field offset: 0x6C
	[SerializeField]
	private bool m_FsrOverrideSharpness; //Field offset: 0x70
	[SerializeField]
	private float m_FsrSharpness; //Field offset: 0x74
	[SerializeField]
	private bool m_EnableLODCrossFade; //Field offset: 0x78
	[SerializeField]
	private LODCrossFadeDitheringType m_LODCrossFadeDitheringType; //Field offset: 0x7C
	[SerializeField]
	private ShEvalMode m_ShEvalMode; //Field offset: 0x80
	[SerializeField]
	private LightProbeSystem m_LightProbeSystem; //Field offset: 0x84
	[SerializeField]
	private ProbeVolumeTextureMemoryBudget m_ProbeVolumeMemoryBudget; //Field offset: 0x88
	[SerializeField]
	private ProbeVolumeBlendingTextureMemoryBudget m_ProbeVolumeBlendingMemoryBudget; //Field offset: 0x8C
	[FormerlySerializedAs("m_SupportProbeVolumeStreaming")]
	[SerializeField]
	private bool m_SupportProbeVolumeGPUStreaming; //Field offset: 0x90
	[SerializeField]
	private bool m_SupportProbeVolumeDiskStreaming; //Field offset: 0x91
	[SerializeField]
	private bool m_SupportProbeVolumeScenarios; //Field offset: 0x92
	[SerializeField]
	private bool m_SupportProbeVolumeScenarioBlending; //Field offset: 0x93
	[SerializeField]
	private ProbeVolumeSHBands m_ProbeVolumeSHBands; //Field offset: 0x94
	[SerializeField]
	private LightRenderingMode m_MainLightRenderingMode; //Field offset: 0x98
	[SerializeField]
	private bool m_MainLightShadowsSupported; //Field offset: 0x9C
	[SerializeField]
	private ShadowResolution m_MainLightShadowmapResolution; //Field offset: 0xA0
	[SerializeField]
	private LightRenderingMode m_AdditionalLightsRenderingMode; //Field offset: 0xA4
	[SerializeField]
	private int m_AdditionalLightsPerObjectLimit; //Field offset: 0xA8
	[SerializeField]
	private bool m_AdditionalLightShadowsSupported; //Field offset: 0xAC
	[SerializeField]
	private ShadowResolution m_AdditionalLightsShadowmapResolution; //Field offset: 0xB0
	[SerializeField]
	private int m_AdditionalLightsShadowResolutionTierLow; //Field offset: 0xB4
	[SerializeField]
	private int m_AdditionalLightsShadowResolutionTierMedium; //Field offset: 0xB8
	[SerializeField]
	private int m_AdditionalLightsShadowResolutionTierHigh; //Field offset: 0xBC
	[SerializeField]
	private bool m_ReflectionProbeBlending; //Field offset: 0xC0
	[SerializeField]
	private bool m_ReflectionProbeBoxProjection; //Field offset: 0xC1
	[SerializeField]
	private bool m_ReflectionProbeAtlas; //Field offset: 0xC2
	[SerializeField]
	private float m_ShadowDistance; //Field offset: 0xC4
	[SerializeField]
	private int m_ShadowCascadeCount; //Field offset: 0xC8
	[SerializeField]
	private float m_Cascade2Split; //Field offset: 0xCC
	[SerializeField]
	private Vector2 m_Cascade3Split; //Field offset: 0xD0
	[SerializeField]
	private Vector3 m_Cascade4Split; //Field offset: 0xD8
	[SerializeField]
	private float m_CascadeBorder; //Field offset: 0xE4
	[SerializeField]
	private float m_ShadowDepthBias; //Field offset: 0xE8
	[SerializeField]
	private float m_ShadowNormalBias; //Field offset: 0xEC
	[SerializeField]
	private bool m_SoftShadowsSupported; //Field offset: 0xF0
	[SerializeField]
	private bool m_ConservativeEnclosingSphere; //Field offset: 0xF1
	[SerializeField]
	private int m_NumIterationsEnclosingSphere; //Field offset: 0xF4
	[SerializeField]
	private SoftShadowQuality m_SoftShadowQuality; //Field offset: 0xF8
	[SerializeField]
	private LightCookieResolution m_AdditionalLightsCookieResolution; //Field offset: 0xFC
	[SerializeField]
	private LightCookieFormat m_AdditionalLightsCookieFormat; //Field offset: 0x100
	[SerializeField]
	private bool m_UseSRPBatcher; //Field offset: 0x104
	[SerializeField]
	private bool m_SupportsDynamicBatching; //Field offset: 0x105
	[SerializeField]
	private bool m_MixedLightingSupported; //Field offset: 0x106
	[SerializeField]
	private bool m_SupportsLightCookies; //Field offset: 0x107
	[SerializeField]
	private bool m_SupportsLightLayers; //Field offset: 0x108
	[Obsolete("#from(6000.0) #breakingFrom(6000.4)", True)]
	[SerializeField]
	private StoreActionsOptimization m_StoreActionsOptimization; //Field offset: 0x10C
	[SerializeField]
	private bool m_UseAdaptivePerformance; //Field offset: 0x110
	[SerializeField]
	private ColorGradingMode m_ColorGradingMode; //Field offset: 0x114
	[SerializeField]
	private int m_ColorGradingLutSize; //Field offset: 0x118
	[SerializeField]
	private bool m_AllowPostProcessAlphaOutput; //Field offset: 0x11C
	[SerializeField]
	private bool m_UseFastSRGBLinearConversion; //Field offset: 0x11D
	[SerializeField]
	private bool m_SupportDataDrivenLensFlare; //Field offset: 0x11E
	[SerializeField]
	private bool m_SupportScreenSpaceLensFlare; //Field offset: 0x11F
	[FormerlySerializedAs("m_MacroBatcherMode")]
	[SerializeField]
	private GPUResidentDrawerMode m_GPUResidentDrawerMode; //Field offset: 0x120
	[SerializeField]
	private float m_SmallMeshScreenPercentage; //Field offset: 0x124
	[SerializeField]
	private bool m_GPUResidentDrawerEnableOcclusionCullingInCameras; //Field offset: 0x128
	[SerializeField]
	private ShadowQuality m_ShadowType; //Field offset: 0x12C
	[SerializeField]
	private bool m_LocalShadowsSupported; //Field offset: 0x130
	[SerializeField]
	private ShadowResolution m_LocalShadowsAtlasResolution; //Field offset: 0x134
	[SerializeField]
	private int m_MaxPixelLights; //Field offset: 0x138
	[SerializeField]
	private ShadowResolution m_ShadowAtlasResolution; //Field offset: 0x13C
	[SerializeField]
	private VolumeFrameworkUpdateMode m_VolumeFrameworkUpdateMode; //Field offset: 0x140
	[SerializeField]
	private VolumeProfile m_VolumeProfile; //Field offset: 0x148
	[Obsolete("Kept for migration. #from(2023.3")]
	[SerializeField]
	internal ProbeVolumeSceneData apvScenesData; //Field offset: 0x150
	[SerializeField]
	private int m_ShaderVariantLogLevel; //Field offset: 0x158
	[Obsolete("This is obsolete, please use shadowCascadeCount instead. #from(2021.1)")]
	[SerializeField]
	private ShadowCascadesOption m_ShadowCascades; //Field offset: 0x15C
	[Obsolete("Moved to UniversalRenderPipelineRuntimeTextures on GraphicsSettings. #from(2023.3)")]
	[SerializeField]
	private TextureResources m_Textures; //Field offset: 0x160

	internal GraphicsFormat additionalLightsCookieFormat
	{
		 get { } //Length: 552
	}

	internal Vector2Int additionalLightsCookieResolution
	{
		 get { } //Length: 12
	}

	public LightRenderingMode additionalLightsRenderingMode
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int additionalLightsShadowmapResolution
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int additionalLightsShadowResolutionTierHigh
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int additionalLightsShadowResolutionTierLow
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int additionalLightsShadowResolutionTierMedium
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool allowPostProcessAlphaOutput
	{
		 get { } //Length: 8
	}

	public float cascade2Split
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 cascade3Split
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector3 cascade4Split
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float cascadeBorder
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int colorGradingLutSize
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public ColorGradingMode colorGradingMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool conservativeEnclosingSphere
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Material decalMaterial
	{
		 get { } //Length: 8
	}

	public override Material default2DMaskMaterial
	{
		 get { } //Length: 8
	}

	public override Material default2DMaterial
	{
		 get { } //Length: 8
	}

	public override Material defaultLineMaterial
	{
		 get { } //Length: 8
	}

	public override Material defaultMaterial
	{
		 get { } //Length: 8
	}

	public override Material defaultParticleMaterial
	{
		 get { } //Length: 8
	}

	public override Shader defaultShader
	{
		 get { } //Length: 180
	}

	public override Material defaultTerrainMaterial
	{
		 get { } //Length: 8
	}

	public bool enableLODCrossFade
	{
		 get { } //Length: 8
	}

	public bool fsrOverrideSharpness
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float fsrSharpness
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool gpuResidentDrawerEnableOcclusionCullingInCameras
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public GPUResidentDrawerMode gpuResidentDrawerMode
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public HDRColorBufferPrecision hdrColorBufferPrecision
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Obsolete("This property is not used. #from(6000.3)", False)]
	public IntermediateTextureMode intermediateTextureMode
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public bool isImmediateModeSupported
	{
		 get { } //Length: 8
	}

	public bool isStpUsed
	{
		 get { } //Length: 16
	}

	[Obsolete("This is obsolete, please use renderingLayerMaskNames instead. #from(2023.1) #breakingFrom(2023.1)", True)]
	public string[] lightLayerMaskNames
	{
		 get { } //Length: 68
	}

	public LightProbeSystem lightProbeSystem
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public LODCrossFadeDitheringType lodCrossFadeDitheringType
	{
		 get { } //Length: 8
	}

	public LightRenderingMode mainLightRenderingMode
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int mainLightShadowmapResolution
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int maxAdditionalLightsCount
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public ProbeVolumeSHBands maxSHBands
	{
		 get { } //Length: 28
	}

	public int msaaSampleCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int numIterationsEnclosingSphere
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Downsampling opaqueDownsampling
	{
		 get { } //Length: 8
	}

	[Obsolete("This property is obsolete. Use RenderingLayerMask API and Tags & Layers project settings instead. #from(2023.3)")]
	public override string[] prefixedRenderingLayerMaskNames
	{
		 get { } //Length: 116
	}

	public ProbeVolumeBlendingTextureMemoryBudget probeVolumeBlendingMemoryBudget
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public ProbeVolumeTextureMemoryBudget probeVolumeMemoryBudget
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	[Obsolete("This property is no longer necessary. #from(2023.3)")]
	public ProbeVolumeSceneData probeVolumeSceneData
	{
		 get { } //Length: 8
	}

	public ProbeVolumeSHBands probeVolumeSHBands
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool reflectionProbeAtlas
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool reflectionProbeBlending
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool reflectionProbeBoxProjection
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public ReadOnlySpan<ScriptableRendererData> rendererDataList
	{
		 get { } //Length: 72
	}

	internal int[] rendererIndexList
	{
		 get { } //Length: 152
	}

	public ReadOnlySpan<ScriptableRenderer> renderers
	{
		 get { } //Length: 72
	}

	[Obsolete("This property is obsolete. Use RenderingLayerMask API and Tags & Layers project settings instead. #from(2023.3)")]
	public override string[] renderingLayerMaskNames
	{
		 get { } //Length: 80
	}

	public override string renderPipelineShaderTag
	{
		 get { } //Length: 64
	}

	public float renderScale
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	protected override bool requiresCompatibleRenderPipelineGlobalSettings
	{
		 get { } //Length: 8
	}

	public ScriptableRenderer scriptableRenderer
	{
		 get { } //Length: 584
	}

	internal ScriptableRendererData scriptableRendererData
	{
		 get { } //Length: 192
	}

	[Obsolete("Use GraphicsSettings.GetRenderPipelineSettings<ShaderStrippingSetting>().shaderVariantLogLevel instead. #from(2022.2)")]
	public ShaderVariantLogLevel shaderVariantLogLevel
	{
		 get { } //Length: 116
		 set { } //Length: 124
	}

	public int shadowCascadeCount
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	[Obsolete("This is obsolete, please use shadowCascadeCount instead. #from(2021.1) #breakingFrom(2023.1)", True)]
	public ShadowCascadesOption shadowCascadeOption
	{
		 get { } //Length: 128
		 set { } //Length: 104
	}

	public float shadowDepthBias
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public float shadowDistance
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public float shadowNormalBias
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public ShEvalMode shEvalMode
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public float smallMeshScreenPercentage
	{
		 get { } //Length: 8
		 set { } //Length: 184
	}

	internal SoftShadowQuality softShadowQuality
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Obsolete("#from(6000.0) #breakingFrom(6000.4)", True)]
	public StoreActionsOptimization storeActionsOptimization
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool supportDataDrivenLensFlare
	{
		 get { } //Length: 8
	}

	public bool supportProbeVolume
	{
		 get { } //Length: 16
	}

	public bool supportProbeVolumeDiskStreaming
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool supportProbeVolumeGPUStreaming
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool supportProbeVolumeScenarioBlending
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool supportProbeVolumeScenarios
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	[Obsolete("This is obsolete, use supportProbeVolumeGPUStreaming instead. #from(2023.3)")]
	public bool supportProbeVolumeStreaming
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool supportsAdditionalLightShadows
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool supportsCameraDepthTexture
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool supportsCameraOpaqueTexture
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool supportScreenSpaceLensFlare
	{
		 get { } //Length: 8
	}

	[Obsolete("supportsDynamicBatching is deprecated and will be removed in a future release. #from(6000.5)", False)]
	public bool supportsDynamicBatching
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool supportsHDR
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool supportsLightCookies
	{
		 get { } //Length: 8
	}

	[Obsolete("This is obsolete, use useRenderingLayers instead. #from(2023.1) #breakingFrom(2023.1)", True)]
	public bool supportsLightLayers
	{
		 get { } //Length: 8
	}

	public bool supportsMainLightShadows
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool supportsMixedLighting
	{
		 get { } //Length: 8
	}

	public bool supportsSoftShadows
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool supportsTerrainHoles
	{
		 get { } //Length: 8
	}

	public override Shader terrainDetailGrassBillboardShader
	{
		 get { } //Length: 140
	}

	public override Shader terrainDetailGrassShader
	{
		 get { } //Length: 140
	}

	public override Shader terrainDetailLitShader
	{
		 get { } //Length: 140
	}

	[Obsolete("Moved to UniversalRenderPipelineRuntimeTextures on GraphicsSettings. #from(2023.3)")]
	public TextureResources textures
	{
		 get { } //Length: 112
	}

	private GPUResidentDrawerSettings UnityEngine.Rendering.IGPUResidentRenderPipeline.gpuResidentDrawerSettings
	{
		 get { } //Length: 228
	}

	public string upscalerName
	{
		 get { } //Length: 24
	}

	public UpscalingFilterSelection upscalingFilter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool useAdaptivePerformance
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool useFastSRGBLinearConversion
	{
		 get { } //Length: 8
	}

	public bool useRenderingLayers
	{
		 get { } //Length: 8
	}

	public bool useSRPBatcher
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VolumeFrameworkUpdateMode volumeFrameworkUpdateMode
	{
		 get { } //Length: 8
	}

	public VolumeProfile volumeProfile
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private static UniversalRenderPipelineAsset() { }

	public UniversalRenderPipelineAsset() { }

	protected override RenderPipeline CreatePipeline() { }

	private void CreateRenderers() { }

	private void DestroyRenderer(ref ScriptableRenderer renderer) { }

	internal void DestroyRenderers() { }

	protected override void EnsureGlobalSettings() { }

	internal GraphicsFormat get_additionalLightsCookieFormat() { }

	internal Vector2Int get_additionalLightsCookieResolution() { }

	public LightRenderingMode get_additionalLightsRenderingMode() { }

	public int get_additionalLightsShadowmapResolution() { }

	public int get_additionalLightsShadowResolutionTierHigh() { }

	public int get_additionalLightsShadowResolutionTierLow() { }

	public int get_additionalLightsShadowResolutionTierMedium() { }

	public bool get_allowPostProcessAlphaOutput() { }

	public float get_cascade2Split() { }

	public Vector2 get_cascade3Split() { }

	public Vector3 get_cascade4Split() { }

	public float get_cascadeBorder() { }

	public int get_colorGradingLutSize() { }

	public ColorGradingMode get_colorGradingMode() { }

	public bool get_conservativeEnclosingSphere() { }

	public Material get_decalMaterial() { }

	public override Material get_default2DMaskMaterial() { }

	public override Material get_default2DMaterial() { }

	public override Material get_defaultLineMaterial() { }

	public override Material get_defaultMaterial() { }

	public override Material get_defaultParticleMaterial() { }

	public override Shader get_defaultShader() { }

	public override Material get_defaultTerrainMaterial() { }

	public bool get_enableLODCrossFade() { }

	public bool get_fsrOverrideSharpness() { }

	public float get_fsrSharpness() { }

	public bool get_gpuResidentDrawerEnableOcclusionCullingInCameras() { }

	public GPUResidentDrawerMode get_gpuResidentDrawerMode() { }

	public HDRColorBufferPrecision get_hdrColorBufferPrecision() { }

	public IntermediateTextureMode get_intermediateTextureMode() { }

	public bool get_isImmediateModeSupported() { }

	public bool get_isStpUsed() { }

	public string[] get_lightLayerMaskNames() { }

	public LightProbeSystem get_lightProbeSystem() { }

	public LODCrossFadeDitheringType get_lodCrossFadeDitheringType() { }

	public LightRenderingMode get_mainLightRenderingMode() { }

	public int get_mainLightShadowmapResolution() { }

	public int get_maxAdditionalLightsCount() { }

	public ProbeVolumeSHBands get_maxSHBands() { }

	public int get_msaaSampleCount() { }

	public int get_numIterationsEnclosingSphere() { }

	public Downsampling get_opaqueDownsampling() { }

	public override string[] get_prefixedRenderingLayerMaskNames() { }

	public ProbeVolumeBlendingTextureMemoryBudget get_probeVolumeBlendingMemoryBudget() { }

	public ProbeVolumeTextureMemoryBudget get_probeVolumeMemoryBudget() { }

	public ProbeVolumeSceneData get_probeVolumeSceneData() { }

	public ProbeVolumeSHBands get_probeVolumeSHBands() { }

	public bool get_reflectionProbeAtlas() { }

	public bool get_reflectionProbeBlending() { }

	public bool get_reflectionProbeBoxProjection() { }

	public ReadOnlySpan<ScriptableRendererData> get_rendererDataList() { }

	internal int[] get_rendererIndexList() { }

	public ReadOnlySpan<ScriptableRenderer> get_renderers() { }

	public override string[] get_renderingLayerMaskNames() { }

	public override string get_renderPipelineShaderTag() { }

	public float get_renderScale() { }

	protected override bool get_requiresCompatibleRenderPipelineGlobalSettings() { }

	public ScriptableRenderer get_scriptableRenderer() { }

	internal ScriptableRendererData get_scriptableRendererData() { }

	public ShaderVariantLogLevel get_shaderVariantLogLevel() { }

	public int get_shadowCascadeCount() { }

	public ShadowCascadesOption get_shadowCascadeOption() { }

	public float get_shadowDepthBias() { }

	public float get_shadowDistance() { }

	public float get_shadowNormalBias() { }

	public ShEvalMode get_shEvalMode() { }

	public float get_smallMeshScreenPercentage() { }

	internal SoftShadowQuality get_softShadowQuality() { }

	public StoreActionsOptimization get_storeActionsOptimization() { }

	public bool get_supportDataDrivenLensFlare() { }

	public bool get_supportProbeVolume() { }

	public bool get_supportProbeVolumeDiskStreaming() { }

	public bool get_supportProbeVolumeGPUStreaming() { }

	public bool get_supportProbeVolumeScenarioBlending() { }

	public bool get_supportProbeVolumeScenarios() { }

	public bool get_supportProbeVolumeStreaming() { }

	public bool get_supportsAdditionalLightShadows() { }

	public bool get_supportsCameraDepthTexture() { }

	public bool get_supportsCameraOpaqueTexture() { }

	public bool get_supportScreenSpaceLensFlare() { }

	public bool get_supportsDynamicBatching() { }

	public bool get_supportsHDR() { }

	public bool get_supportsLightCookies() { }

	public bool get_supportsLightLayers() { }

	public bool get_supportsMainLightShadows() { }

	public bool get_supportsMixedLighting() { }

	public bool get_supportsSoftShadows() { }

	public bool get_supportsTerrainHoles() { }

	public override Shader get_terrainDetailGrassBillboardShader() { }

	public override Shader get_terrainDetailGrassShader() { }

	public override Shader get_terrainDetailLitShader() { }

	public TextureResources get_textures() { }

	public string get_upscalerName() { }

	public UpscalingFilterSelection get_upscalingFilter() { }

	public bool get_useAdaptivePerformance() { }

	public bool get_useFastSRGBLinearConversion() { }

	public bool get_useRenderingLayers() { }

	public bool get_useSRPBatcher() { }

	public VolumeFrameworkUpdateMode get_volumeFrameworkUpdateMode() { }

	public VolumeProfile get_volumeProfile() { }

	internal int GetAdditionalLightsShadowResolution(int additionalLightsShadowResolutionTier) { }

	private Material GetMaterial(DefaultMaterialType materialType) { }

	public ScriptableRenderer GetRenderer(int index) { }

	internal bool IsAtLastVersion() { }

	public bool IsGPUResidentDrawerSupportedBySRP(out string message, out LogType severity) { }

	public ScriptableRendererData LoadBuiltinRendererData(RendererType type = null) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	protected override void OnDisable() { }

	internal void set_additionalLightsRenderingMode(LightRenderingMode value) { }

	public void set_additionalLightsShadowmapResolution(int value) { }

	internal void set_additionalLightsShadowResolutionTierHigh(int value) { }

	internal void set_additionalLightsShadowResolutionTierLow(int value) { }

	internal void set_additionalLightsShadowResolutionTierMedium(int value) { }

	public void set_cascade2Split(float value) { }

	public void set_cascade3Split(Vector2 value) { }

	public void set_cascade4Split(Vector3 value) { }

	public void set_cascadeBorder(float value) { }

	public void set_colorGradingLutSize(int value) { }

	public void set_colorGradingMode(ColorGradingMode value) { }

	public void set_conservativeEnclosingSphere(bool value) { }

	public void set_fsrOverrideSharpness(bool value) { }

	public void set_fsrSharpness(float value) { }

	public void set_gpuResidentDrawerEnableOcclusionCullingInCameras(bool value) { }

	public void set_gpuResidentDrawerMode(GPUResidentDrawerMode value) { }

	public void set_hdrColorBufferPrecision(HDRColorBufferPrecision value) { }

	public void set_intermediateTextureMode(IntermediateTextureMode value) { }

	internal void set_lightProbeSystem(LightProbeSystem value) { }

	internal void set_mainLightRenderingMode(LightRenderingMode value) { }

	public void set_mainLightShadowmapResolution(int value) { }

	public void set_maxAdditionalLightsCount(int value) { }

	public void set_msaaSampleCount(int value) { }

	public void set_numIterationsEnclosingSphere(int value) { }

	internal void set_probeVolumeBlendingMemoryBudget(ProbeVolumeBlendingTextureMemoryBudget value) { }

	internal void set_probeVolumeMemoryBudget(ProbeVolumeTextureMemoryBudget value) { }

	internal void set_probeVolumeSHBands(ProbeVolumeSHBands value) { }

	internal void set_reflectionProbeAtlas(bool value) { }

	internal void set_reflectionProbeBlending(bool value) { }

	internal void set_reflectionProbeBoxProjection(bool value) { }

	public void set_renderScale(float value) { }

	public void set_shaderVariantLogLevel(ShaderVariantLogLevel value) { }

	public void set_shadowCascadeCount(int value) { }

	public void set_shadowCascadeOption(ShadowCascadesOption value) { }

	public void set_shadowDepthBias(float value) { }

	public void set_shadowDistance(float value) { }

	public void set_shadowNormalBias(float value) { }

	internal void set_shEvalMode(ShEvalMode value) { }

	public void set_smallMeshScreenPercentage(float value) { }

	internal void set_softShadowQuality(SoftShadowQuality value) { }

	public void set_storeActionsOptimization(StoreActionsOptimization value) { }

	internal void set_supportProbeVolumeDiskStreaming(bool value) { }

	internal void set_supportProbeVolumeGPUStreaming(bool value) { }

	internal void set_supportProbeVolumeScenarioBlending(bool value) { }

	internal void set_supportProbeVolumeScenarios(bool value) { }

	internal void set_supportProbeVolumeStreaming(bool value) { }

	internal void set_supportsAdditionalLightShadows(bool value) { }

	public void set_supportsCameraDepthTexture(bool value) { }

	public void set_supportsCameraOpaqueTexture(bool value) { }

	public void set_supportsDynamicBatching(bool value) { }

	public void set_supportsHDR(bool value) { }

	internal void set_supportsMainLightShadows(bool value) { }

	internal void set_supportsSoftShadows(bool value) { }

	public void set_upscalingFilter(UpscalingFilterSelection value) { }

	public void set_useAdaptivePerformance(bool value) { }

	public void set_useSRPBatcher(bool value) { }

	public void set_volumeProfile(VolumeProfile value) { }

	internal bool ShouldUseReflectionProbeAtlasBlending(RenderingMode renderingMode) { }

	internal bool ShouldUseReflectionProbeBlending() { }

	private GPUResidentDrawerSettings UnityEngine.Rendering.IGPUResidentRenderPipeline.get_gpuResidentDrawerSettings() { }

	private int ValidatePerObjectLights(int value) { }

	internal bool ValidateRendererData(int index) { }

	internal bool ValidateRendererDataList(bool partial = null) { }

	private float ValidateRenderScale(float value) { }

	private float ValidateShadowBias(float value) { }

}

