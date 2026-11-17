namespace UnityEngine.Rendering.Universal;

public sealed class UniversalRenderer : ScriptableRenderer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlatformDetectionCache <.cctor>b__18_0() { }

	}

	[IsReadOnly]
	private struct ClearCameraParams
	{
		internal readonly bool mustClearColor; //Field offset: 0x0
		internal readonly bool mustClearDepth; //Field offset: 0x1
		internal readonly Color clearValue; //Field offset: 0x4

		internal ClearCameraParams(bool clearColor, bool clearDepth, Color clearVal) { }

	}

	private class CopyToDebugTexturePassData
	{
		internal TextureHandle src; //Field offset: 0x10
		internal TextureHandle dest; //Field offset: 0x20

		public CopyToDebugTexturePassData() { }

	}

	private enum DepthCopySchedule : int
	{
		DuringPrepass = null,
		AfterPrepass = null,
		AfterGBuffer = null,
		AfterOpaques = null,
		AfterSkybox = null,
		AfterTransparents = null,
		None = null,
	}

	private enum OccluderPass : int
	{
		None = null,
		DepthPrepass = null,
		ForwardOpaque = null,
		GBuffer = null,
	}

	private struct RenderPassInputSummary
	{
		internal bool requiresDepthTexture; //Field offset: 0x0
		internal bool requiresNormalsTexture; //Field offset: 0x1
		internal bool requiresColorTexture; //Field offset: 0x2
		internal bool requiresMotionVectors; //Field offset: 0x3
		internal RenderPassEvent requiresNormalTextureEarliestEvent; //Field offset: 0x4
		internal RenderPassEvent requiresDepthTextureEarliestEvent; //Field offset: 0x8

	}

	private const int k_FinalBlitPassQueueOffset = null; //Field offset: 0x0
	private const int k_AfterFinalBlitPassQueueOffset = null; //Field offset: 0x0
	private const string _CameraDepthAttachmentName = null; //Field offset: 0x0
	private const string _SingleCameraTargetAttachmentName = null; //Field offset: 0x0
	private const string _CameraTargetAttachmentBName = null; //Field offset: 0x0
	private const string _CameraTargetAttachmentAName = null; //Field offset: 0x0
	private static RTHandle[] s_RenderGraphCameraColorHandles; //Field offset: 0x0
	private static RTHandle s_RenderGraphCameraDepthHandle; //Field offset: 0x8
	private static int s_CurrentColorHandle; //Field offset: 0x10
	private static RTHandle s_RenderGraphDebugTextureHandle; //Field offset: 0x18
	private static RTHandle s_OffscreenUIColorHandle; //Field offset: 0x20
	private static bool s_RequiresIntermediateAttachments; //Field offset: 0x28
	private DepthOnlyPass m_DepthPrepass; //Field offset: 0x58
	private DepthNormalOnlyPass m_DepthNormalPrepass; //Field offset: 0x60
	private MotionVectorRenderPass m_MotionVectorPass; //Field offset: 0x68
	private MainLightShadowCasterPass m_MainLightShadowCasterPass; //Field offset: 0x70
	private AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass; //Field offset: 0x78
	private GBufferPass m_GBufferPass; //Field offset: 0x80
	private DeferredPass m_DeferredPass; //Field offset: 0x88
	private DrawObjectsPass m_RenderOpaqueForwardOnlyPass; //Field offset: 0x90
	private DrawObjectsPass m_RenderOpaqueForwardPass; //Field offset: 0x98
	private DrawObjectsWithRenderingLayersPass m_RenderOpaqueForwardWithRenderingLayersPass; //Field offset: 0xA0
	private DrawSkyboxPass m_DrawSkyboxPass; //Field offset: 0xA8
	private CopyDepthPass m_CopyDepthPass; //Field offset: 0xB0
	private CopyColorPass m_CopyColorPass; //Field offset: 0xB8
	private TransparentSettingsPass m_TransparentSettingsPass; //Field offset: 0xC0
	private DrawObjectsPass m_RenderTransparentForwardPass; //Field offset: 0xC8
	private InvokeOnRenderObjectCallbackPass m_OnRenderObjectCallbackPass; //Field offset: 0xD0
	private FinalBlitPass m_FinalBlitPass; //Field offset: 0xD8
	private FinalBlitPass m_OffscreenUICoverPrepass; //Field offset: 0xE0
	private CapturePass m_CapturePass; //Field offset: 0xE8
	private XROcclusionMeshPass m_XROcclusionMeshPass; //Field offset: 0xF0
	private CopyDepthPass m_XRCopyDepthPass; //Field offset: 0xF8
	private XRDepthMotionPass m_XRDepthMotionPass; //Field offset: 0x100
	private DrawScreenSpaceUIPass m_DrawOffscreenUIPass; //Field offset: 0x108
	private DrawScreenSpaceUIPass m_DrawOverlayUIPass; //Field offset: 0x110
	private CopyColorPass m_HistoryRawColorCopyPass; //Field offset: 0x118
	private CopyDepthPass m_HistoryRawDepthCopyPass; //Field offset: 0x120
	private StencilCrossFadeRenderPass m_StencilCrossFadeRenderPass; //Field offset: 0x128
	private RTHandle m_TargetColorHandle; //Field offset: 0x130
	private RTHandle m_TargetDepthHandle; //Field offset: 0x138
	private ForwardLights m_ForwardLights; //Field offset: 0x140
	private DeferredLights m_DeferredLights; //Field offset: 0x148
	private RenderingMode m_RenderingMode; //Field offset: 0x150
	private DepthPrimingMode m_DepthPrimingMode; //Field offset: 0x154
	private CopyDepthMode m_CopyDepthMode; //Field offset: 0x158
	private DepthFormat m_CameraDepthAttachmentFormat; //Field offset: 0x15C
	private DepthFormat m_CameraDepthTextureFormat; //Field offset: 0x160
	private StencilState m_DefaultStencilState; //Field offset: 0x164
	private LightCookieManager m_LightCookieManager; //Field offset: 0x170
	private IntermediateTextureMode m_IntermediateTextureMode; //Field offset: 0x178
	private Material m_BlitMaterial; //Field offset: 0x180
	private Material m_BlitHDRMaterial; //Field offset: 0x188
	private Material m_SamplingMaterial; //Field offset: 0x190
	private Material m_BlitOffscreenUICoverMaterial; //Field offset: 0x198
	private Material m_StencilDeferredMaterial; //Field offset: 0x1A0
	private Material m_ClusterDeferredMaterial; //Field offset: 0x1A8
	private Material m_CameraMotionVecMaterial; //Field offset: 0x1B0
	[CompilerGenerated]
	private bool <postProcessEnabled>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private LayerMask <prepassLayerMask>k__BackingField; //Field offset: 0x1BC
	[CompilerGenerated]
	private LayerMask <opaqueLayerMask>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private LayerMask <transparentLayerMask>k__BackingField; //Field offset: 0x1C4
	[CompilerGenerated]
	private bool <shadowTransparentReceive>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly bool <useTileOnlyMode>k__BackingField; //Field offset: 0x1C9
	private ValidationHandler m_ValidationHandler; //Field offset: 0x1D0
	private Material m_DebugBlitMaterial; //Field offset: 0x1D8
	private bool m_RequiresRenderingLayer; //Field offset: 0x1E0
	private Event m_RenderingLayersEvent; //Field offset: 0x1E4
	private MaskSize m_RenderingLayersMaskSize; //Field offset: 0x1E8
	private bool m_RenderingLayerProvidesRenderObjectPass; //Field offset: 0x1EC
	private bool m_RenderingLayerProvidesByDepthNormalPass; //Field offset: 0x1ED
	private string m_RenderingLayersTextureName; //Field offset: 0x1F0
	private ColorGradingLutPass m_ColorGradingLutPassRenderGraph; //Field offset: 0x1F8
	private PostProcess m_PostProcess; //Field offset: 0x200
	private bool m_IssuedGPUOcclusionUnsupportedMsg; //Field offset: 0x208

	internal bool accurateGbufferNormals
	{
		 get { } //Length: 32
	}

	internal GraphicsFormat cameraDepthAttachmentFormat
	{
		 get { } //Length: 92
	}

	internal GraphicsFormat cameraDepthTextureFormat
	{
		 get { } //Length: 92
	}

	private RTHandle currentRenderGraphCameraColorHandle
	{
		 get { } //Length: 160
	}

	internal DeferredLights deferredLights
	{
		 get { } //Length: 8
	}

	private bool deferredModeUnsupported
	{
		 get { } //Length: 76
	}

	public DepthPrimingMode depthPrimingMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool needTransparencyPass
	{
		 get { } //Length: 208
	}

	private RTHandle nextRenderGraphCameraColorHandle
	{
		 get { } //Length: 152
	}

	internal LayerMask opaqueLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool postProcessEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal LayerMask prepassLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal RenderingMode renderingModeActual
	{
		 get { } //Length: 76
	}

	internal RenderingMode renderingModeRequested
	{
		 get { } //Length: 8
	}

	internal bool shadowTransparentReceive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool supportsGPUOcclusion
	{
		 get { } //Length: 188
	}

	internal LayerMask transparentLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool usesClusterLightLoop
	{
		 get { } //Length: 52
	}

	internal bool usesDeferredLighting
	{
		 get { } //Length: 44
	}

	internal bool useTileOnlyMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static UniversalRenderer() { }

	public UniversalRenderer(UniversalRendererData data) { }

	private void AddRequirementsOfInternalFeatures(ref RenderPassInputSummary inputSummary, UniversalCameraData cameraData, bool postProcessingEnabled, bool renderingLayerProvidesByDepthNormalPass, MotionVectorRenderPass motionVectorPass, CopyDepthMode copyDepthMode) { }

	private static bool AllowPartialDepthNormalsPrepass(bool isDeferred, RenderPassInputSummary renderPassInputSummary, bool useDepthPriming) { }

	private void BlitEmptyTexture(RenderGraph renderGraph, in TextureHandle destination, string passName = null) { }

	private void BlitToDebugTexture(RenderGraph renderGraph, in TextureHandle source, in TextureHandle destination, bool isSourceTextureColor = null) { }

	private static DepthCopySchedule CalculateDepthCopySchedule(RenderPassEvent earliestDepthReadEvent, bool hasFullPrepass) { }

	private DepthCopySchedule CalculateDepthCopySchedules(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, bool isDeferred, bool requiresDepthPrepass, bool hasFullPrepass) { }

	private Rect CalculateUVRect(UniversalCameraData cameraData, float width, float height) { }

	private static bool CanCopyDepth(UniversalCameraData cameraData) { }

	private void CleanupRenderGraphResources() { }

	private void CopyDepthToDepthTexture(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	private void CorrectForTextureAspectRatio(ref float width, ref float height, float sourceWidth, float sourceHeight) { }

	private void CreateCameraDepthCopyTexture(RenderGraph renderGraph, TextureDesc descriptor, bool isDepthTexture, Color clearColor) { }

	private void CreateCameraNormalsTexture(RenderGraph renderGraph, TextureDesc descriptor) { }

	private void CreateDebugTexture(RenderTextureDescriptor descriptor) { }

	private void CreateIntermediateCameraColorAttachment(RenderGraph renderGraph, UniversalCameraData cameraData, in TextureDesc cameraDescriptor, bool clearColor, Color clearBackgroundColor) { }

	private void CreateIntermediateCameraDepthAttachment(RenderGraph renderGraph, UniversalCameraData cameraData, in TextureDesc cameraDescriptor, bool clearDepth, Color clearBackgroundDepth, bool depthTextureIsDepthFormat) { }

	private void CreateMotionVectorTextures(RenderGraph renderGraph, TextureDesc descriptor) { }

	private void CreateOffscreenUITexture(RenderGraph renderGraph, TextureDesc descriptor) { }

	private void CreateRenderGraphCameraRenderTargets(RenderGraph renderGraph, bool isCameraTargetOffscreenDepth, bool requireIntermediateAttachments, bool depthTextureIsDepthFormat) { }

	internal static TextureHandle CreateRenderGraphTexture(RenderGraph renderGraph, in TextureDesc desc, string name, bool clear, Color clearColor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool discardOnLastUse = null) { }

	public static TextureHandle CreateRenderGraphTexture(RenderGraph renderGraph, RenderTextureDescriptor desc, string name, bool clear, FilterMode filterMode = null, TextureWrapMode wrapMode = null) { }

	internal static TextureHandle CreateRenderGraphTexture(RenderGraph renderGraph, in RenderTextureDescriptor desc, string name, bool clear, Color color, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool discardOnLastUse = null) { }

	private void CreateRenderingLayersTexture(RenderGraph renderGraph, TextureDesc descriptor) { }

	private bool DebugHandlerRequireDepthPass(UniversalCameraData cameraData) { }

	private void DepthNormalPrepassRender(RenderGraph renderGraph, RenderPassInputSummary renderPassInputs, in TextureHandle depthTarget, uint batchLayerMask, bool setGlobalDepth, bool setGlobalTextures, bool partialPass) { }

	protected override void Dispose(bool disposing) { }

	private void ExecuteScheduledDepthCopyWithMotion(RenderGraph renderGraph, UniversalResourceData resourceData, bool renderMotionVectors) { }

	public override void FinishRendering(CommandBuffer cmd) { }

	internal bool get_accurateGbufferNormals() { }

	internal GraphicsFormat get_cameraDepthAttachmentFormat() { }

	internal GraphicsFormat get_cameraDepthTextureFormat() { }

	private RTHandle get_currentRenderGraphCameraColorHandle() { }

	internal DeferredLights get_deferredLights() { }

	private bool get_deferredModeUnsupported() { }

	public DepthPrimingMode get_depthPrimingMode() { }

	internal bool get_needTransparencyPass() { }

	private RTHandle get_nextRenderGraphCameraColorHandle() { }

	[CompilerGenerated]
	internal LayerMask get_opaqueLayerMask() { }

	[CompilerGenerated]
	internal bool get_postProcessEnabled() { }

	[CompilerGenerated]
	internal LayerMask get_prepassLayerMask() { }

	internal RenderingMode get_renderingModeActual() { }

	internal RenderingMode get_renderingModeRequested() { }

	[CompilerGenerated]
	internal bool get_shadowTransparentReceive() { }

	public override bool get_supportsGPUOcclusion() { }

	[CompilerGenerated]
	internal LayerMask get_transparentLayerMask() { }

	internal bool get_usesClusterLightLoop() { }

	internal bool get_usesDeferredLighting() { }

	[CompilerGenerated]
	internal bool get_useTileOnlyMode() { }

	private ClearCameraParams GetClearCameraParams(UniversalCameraData cameraData) { }

	private static RenderPassInputSummary GetRenderPassInputs(List<ScriptableRenderPass> activeRenderPassQueue) { }

	internal static void GetTextureDesc(in RenderTextureDescriptor desc, out TextureDesc rgDesc) { }

	private static bool HasActiveRenderFeatures(List<ScriptableRendererFeature> rendererFeatures) { }

	private static bool HasPassesRequiringIntermediateTexture(List<ScriptableRenderPass> activeRenderPassQueue) { }

	private void ImportBackBuffers(RenderGraph renderGraph, UniversalCameraData cameraData, Color clearBackgroundColor, bool isCameraTargetOffscreenDepth) { }

	private void InstanceOcclusionTest(RenderGraph renderGraph, UniversalCameraData cameraData, OcclusionTest occlusionTest) { }

	private static bool IsDepthPrimingEnabledRenderGraph(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, DepthPrimingMode depthPrimingMode, bool requirePrepassForTextures, bool usesDeferredLighting) { }

	private static bool IsGLDevice() { }

	private static bool IsGLESDevice() { }

	public static bool IsOffscreenDepthTexture(UniversalCameraData cameraData) { }

	public static bool IsOffscreenDepthTexture(ref CameraData cameraData) { }

	private static bool IsScalableBufferManagerUsed(UniversalCameraData cameraData) { }

	private static bool IsWebGL() { }

	private void OnAfterRendering(RenderGraph renderGraph, bool applyPostProcessing) { }

	private void OnBeforeRendering(RenderGraph renderGraph) { }

	public override void OnBeginRenderGraphFrame() { }

	public override void OnEndRenderGraphFrame() { }

	internal override void OnFinishRenderGraphRendering(CommandBuffer cmd) { }

	private void OnMainRendering(RenderGraph renderGraph, ScriptableRenderContext context, in RenderPassInputSummary renderPassInputs, bool requiresPrepass) { }

	private void OnOffscreenDepthTextureRendering(RenderGraph renderGraph, ScriptableRenderContext context, UniversalResourceData resourceData, UniversalCameraData cameraData) { }

	internal override void OnRecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context) { }

	internal static bool PlatformRequiresExplicitMsaaResolve() { }

	private void RecordCustomPassesWithDepthCopyAndMotion(RenderGraph renderGraph, UniversalResourceData resourceData, RenderPassEvent earliestDepthReadEvent, RenderPassEvent currentEvent, bool renderMotionVectors) { }

	internal override void ReleaseRenderTargets() { }

	private void RenderMotionVectors(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	private void RenderRawColorDepthHistory(RenderGraph renderGraph, UniversalCameraData cameraData, UniversalResourceData resourceData) { }

	private bool RequirePrepassForTextures(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs) { }

	private bool RequiresIntermediateAttachments(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, bool requireCopyFromDepth, bool applyPostProcessing) { }

	private static bool RequiresIntermediateColorTexture(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, bool usesDeferredLighting, bool applyPostProcessing) { }

	public void set_depthPrimingMode(DepthPrimingMode value) { }

	[CompilerGenerated]
	internal void set_opaqueLayerMask(LayerMask value) { }

	[CompilerGenerated]
	internal void set_postProcessEnabled(bool value) { }

	[CompilerGenerated]
	internal void set_prepassLayerMask(LayerMask value) { }

	[CompilerGenerated]
	internal void set_shadowTransparentReceive(bool value) { }

	[CompilerGenerated]
	internal void set_transparentLayerMask(LayerMask value) { }

	internal void SetRenderingLayersGlobalTextures(RenderGraph renderGraph) { }

	private void SetupAfterPostRenderGraphFinalPassDebug(RenderGraph renderGraph, ContextContainer frameData) { }

	public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData) { }

	private void SetupRenderGraphFinalPassDebug(RenderGraph renderGraph, ContextContainer frameData) { }

	internal void SetupRenderGraphLights(RenderGraph renderGraph, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	private void SetupRenderingLayers(int msaaSamples) { }

	private void SetupTargetHandles(UniversalCameraData cameraData) { }

	private static void SetupVFXCameraBuffer(UniversalCameraData cameraData) { }

	public override int SupportedCameraStackingTypes() { }

	protected internal override bool SupportsCameraNormals() { }

	protected internal override bool SupportsCameraOpaque() { }

	protected internal override bool SupportsMotionVectors() { }

	private void UpdateCameraHistory(UniversalCameraData cameraData) { }

	private void UpdateInstanceOccluders(RenderGraph renderGraph, UniversalCameraData cameraData, TextureHandle depthTexture) { }

	internal override void UpdateSupportedRenderingFeatures() { }

}

