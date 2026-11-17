namespace UnityEngine.Rendering.Universal;

[DisallowMultipleRendererFeature("Decal")]
[SupportedOnRenderer(typeof(UniversalRendererData))]
[Tooltip("With this Renderer Feature, Unity can project specific Materials (decals) onto other objects in the Scene.")]
public class DecalRendererFeature : ScriptableRendererFeature
{
	[CompilerGenerated]
	private static readonly SharedDecalEntityManager <sharedDecalEntityManager>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private DecalSettings m_Settings; //Field offset: 0x28
	private DecalTechnique m_Technique; //Field offset: 0x30
	private DBufferSettings m_DBufferSettings; //Field offset: 0x38
	private DecalScreenSpaceSettings m_ScreenSpaceSettings; //Field offset: 0x40
	private bool m_RecreateSystems; //Field offset: 0x48
	private DecalPreviewPass m_DecalPreviewPass; //Field offset: 0x50
	private DecalEntityManager m_DecalEntityManager; //Field offset: 0x58
	private DecalUpdateCachedSystem m_DecalUpdateCachedSystem; //Field offset: 0x60
	private DecalUpdateCullingGroupSystem m_DecalUpdateCullingGroupSystem; //Field offset: 0x68
	private DecalUpdateCulledSystem m_DecalUpdateCulledSystem; //Field offset: 0x70
	private DecalCreateDrawCallSystem m_DecalCreateDrawCallSystem; //Field offset: 0x78
	private DecalDrawErrorSystem m_DrawErrorSystem; //Field offset: 0x80
	private DBufferCopyDepthPass m_CopyDepthPass; //Field offset: 0x88
	private DBufferRenderPass m_DBufferRenderPass; //Field offset: 0x90
	private DecalForwardEmissivePass m_ForwardEmissivePass; //Field offset: 0x98
	private DecalDrawDBufferSystem m_DecalDrawDBufferSystem; //Field offset: 0xA0
	private DecalDrawFowardEmissiveSystem m_DecalDrawForwardEmissiveSystem; //Field offset: 0xA8
	private Material m_DBufferClearMaterial; //Field offset: 0xB0
	private DecalScreenSpaceRenderPass m_ScreenSpaceDecalRenderPass; //Field offset: 0xB8
	private DecalDrawScreenSpaceSystem m_DecalDrawScreenSpaceSystem; //Field offset: 0xC0
	private DecalSkipCulledSystem m_DecalSkipCulledSystem; //Field offset: 0xC8
	private DecalGBufferRenderPass m_GBufferRenderPass; //Field offset: 0xD0
	private DecalDrawGBufferSystem m_DrawGBufferSystem; //Field offset: 0xD8
	private DeferredLights m_DeferredLights; //Field offset: 0xE0

	internal bool intermediateRendering
	{
		 get { } //Length: 16
	}

	internal static bool isGLDevice
	{
		 get { } //Length: 52
	}

	internal bool requiresDecalLayers
	{
		 get { } //Length: 24
	}

	internal DecalSettings settings
	{
		 get { } //Length: 8
	}

	private static SharedDecalEntityManager sharedDecalEntityManager
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static DecalRendererFeature() { }

	public DecalRendererFeature() { }

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	[Conditional("ENABLE_ADAPTIVE_PERFORMANCE")]
	private void ChangeAdaptivePerformanceDrawDistances() { }

	public override void Create() { }

	protected override void Dispose(bool disposing) { }

	internal bool get_intermediateRendering() { }

	internal static bool get_isGLDevice() { }

	internal bool get_requiresDecalLayers() { }

	internal DecalSettings get_settings() { }

	[CompilerGenerated]
	private static SharedDecalEntityManager get_sharedDecalEntityManager() { }

	internal DBufferSettings GetDBufferSettings() { }

	internal DecalScreenSpaceSettings GetScreenSpaceSettings() { }

	internal DecalTechnique GetTechnique(bool isDeferred, bool needsGBufferAccurateNormals, bool checkForInvalidTechniques = null) { }

	internal DecalTechnique GetTechnique(ScriptableRenderer renderer) { }

	internal DecalTechnique GetTechnique(ScriptableRendererData renderer) { }

	private bool IsAutomaticDBuffer() { }

	public override void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData) { }

	private bool RecreateSystemsIfNeeded(ScriptableRenderer renderer, in CameraData cameraData) { }

	internal override bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out Event atEvent, out MaskSize maskSize) { }

}

