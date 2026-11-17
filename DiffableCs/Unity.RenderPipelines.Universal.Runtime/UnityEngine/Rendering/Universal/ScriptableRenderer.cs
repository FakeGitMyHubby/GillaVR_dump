namespace UnityEngine.Rendering.Universal;

public abstract class ScriptableRenderer : AlignOfHelper<GPUDrivenMaterial>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__10_0(PassData data, RasterGraphContext rgContext) { }

	}

	private class BeginXRPassData
	{
		internal UniversalCameraData cameraData; //Field offset: 0x10

		public BeginXRPassData() { }

	}

	private class DrawGizmosPassData
	{
		public RendererListHandle gizmoRenderList; //Field offset: 0x10
		public TextureHandle color; //Field offset: 0x1C
		public TextureHandle depth; //Field offset: 0x2C

		public DrawGizmosPassData() { }

	}

	private class DrawWireOverlayPassData
	{
		public RendererListHandle wireOverlayList; //Field offset: 0x10

		public DrawWireOverlayPassData() { }

	}

	private class DummyData
	{

		public DummyData() { }

	}

	private class EndXRPassData
	{
		public UniversalCameraData cameraData; //Field offset: 0x10

		public EndXRPassData() { }

	}

	private class PassData
	{
		internal ScriptableRenderer renderer; //Field offset: 0x10
		internal UniversalCameraData cameraData; //Field offset: 0x18
		internal TextureHandle target; //Field offset: 0x20
		internal Vector2Int cameraTargetSizeCopy; //Field offset: 0x30

		public PassData() { }

	}

	private static class Profiling
	{
		private const string k_Name = null; //Field offset: 0x0
		public static readonly ProfilingSampler setPerCameraShaderVariables; //Field offset: 0x0
		public static readonly ProfilingSampler sortRenderPasses; //Field offset: 0x8
		public static readonly ProfilingSampler recordRenderGraph; //Field offset: 0x10
		public static readonly ProfilingSampler setupCamera; //Field offset: 0x18
		public static readonly ProfilingSampler vfxProcessCamera; //Field offset: 0x20
		public static readonly ProfilingSampler addRenderPasses; //Field offset: 0x28
		public static readonly ProfilingSampler clearRenderingState; //Field offset: 0x30
		public static readonly ProfilingSampler internalFinishRenderingCommon; //Field offset: 0x38
		public static readonly ProfilingSampler drawGizmos; //Field offset: 0x40
		public static readonly ProfilingSampler drawWireOverlay; //Field offset: 0x48
		internal static readonly ProfilingSampler beginXRRendering; //Field offset: 0x50
		internal static readonly ProfilingSampler endXRRendering; //Field offset: 0x58
		internal static readonly ProfilingSampler initRenderGraphFrame; //Field offset: 0x60
		internal static readonly ProfilingSampler setEditorTarget; //Field offset: 0x68

		private static Profiling() { }

	}

	public class RenderingFeatures
	{
		[CompilerGenerated]
		private bool <cameraStacking>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private bool <msaa>k__BackingField; //Field offset: 0x11
		[CompilerGenerated]
		private bool <overlayCamera>k__BackingField; //Field offset: 0x12
		[CompilerGenerated]
		private bool <supportsHDR>k__BackingField; //Field offset: 0x13
		[CompilerGenerated]
		private bool <postProcessing>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private bool <upscaling>k__BackingField; //Field offset: 0x15
		[CompilerGenerated]
		private bool <gpuOcclusionCulling>k__BackingField; //Field offset: 0x16
		[CompilerGenerated]
		private bool <antiAliasing>k__BackingField; //Field offset: 0x17
		[CompilerGenerated]
		private bool <cameraOpaqueTexture>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private bool <cameraDepthTexture>k__BackingField; //Field offset: 0x19
		[CompilerGenerated]
		private bool <deferredLighting>k__BackingField; //Field offset: 0x1A

		internal bool antiAliasing
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal bool cameraDepthTexture
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal bool cameraOpaqueTexture
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		[Obsolete("cameraStacking has been deprecated use SupportedCameraRenderTypes() in ScriptableRenderer instead. #from(2022.2) #breakingFrom(2023.1)", True)]
		public bool cameraStacking
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal bool deferredLighting
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal bool gpuOcclusionCulling
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public bool msaa
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal bool overlayCamera
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal bool postProcessing
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal bool supportsHDR
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal bool upscaling
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public RenderingFeatures() { }

		[CompilerGenerated]
		internal bool get_antiAliasing() { }

		[CompilerGenerated]
		internal bool get_cameraDepthTexture() { }

		[CompilerGenerated]
		internal bool get_cameraOpaqueTexture() { }

		[CompilerGenerated]
		public bool get_cameraStacking() { }

		[CompilerGenerated]
		internal bool get_deferredLighting() { }

		[CompilerGenerated]
		internal bool get_gpuOcclusionCulling() { }

		[CompilerGenerated]
		public bool get_msaa() { }

		[CompilerGenerated]
		internal bool get_overlayCamera() { }

		[CompilerGenerated]
		internal bool get_postProcessing() { }

		[CompilerGenerated]
		internal bool get_supportsHDR() { }

		[CompilerGenerated]
		internal bool get_upscaling() { }

		[CompilerGenerated]
		internal void set_antiAliasing(bool value) { }

		[CompilerGenerated]
		internal void set_cameraDepthTexture(bool value) { }

		[CompilerGenerated]
		internal void set_cameraOpaqueTexture(bool value) { }

		[CompilerGenerated]
		public void set_cameraStacking(bool value) { }

		[CompilerGenerated]
		internal void set_deferredLighting(bool value) { }

		[CompilerGenerated]
		internal void set_gpuOcclusionCulling(bool value) { }

		[CompilerGenerated]
		public void set_msaa(bool value) { }

		[CompilerGenerated]
		internal void set_overlayCamera(bool value) { }

		[CompilerGenerated]
		internal void set_postProcessing(bool value) { }

		[CompilerGenerated]
		internal void set_supportsHDR(bool value) { }

		[CompilerGenerated]
		internal void set_upscaling(bool value) { }

	}

	private class VFXProcessCameraPassData
	{
		internal UniversalRenderingData renderingData; //Field offset: 0x10
		internal Camera camera; //Field offset: 0x18
		internal VFXCameraXRSettings cameraXRSettings; //Field offset: 0x20
		internal XRPass xrPass; //Field offset: 0x30

		public VFXProcessCameraPassData() { }

	}

	internal static ScriptableRenderer current; //Field offset: 0x0
	private static Plane[] s_Planes; //Field offset: 0x8
	private static Vector4[] s_VectorPlanes; //Field offset: 0x10
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DebugHandler <DebugHandler>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RenderingFeatures <supportedRenderingFeatures>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private GraphicsDeviceType[] <unsupportedGraphicsDeviceTypes>k__BackingField; //Field offset: 0x28
	private List<ScriptableRenderPass> m_ActiveRenderPassQueue; //Field offset: 0x30
	private List<ScriptableRendererFeature> m_RendererFeatures; //Field offset: 0x38
	private bool m_IsPipelineExecuting; //Field offset: 0x40
	private ContextContainer m_frameData; //Field offset: 0x48
	[CompilerGenerated]
	private bool <useDepthPriming>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <stripShadowsOffVariants>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private bool <stripAdditionalLightOffVariants>k__BackingField; //Field offset: 0x52

	protected List<ScriptableRenderPass> activeRenderPassQueue
	{
		 get { } //Length: 8
	}

	internal DebugHandler DebugHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal ContextContainer frameData
	{
		 get { } //Length: 8
	}

	internal string name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected List<ScriptableRendererFeature> rendererFeatures
	{
		 get { } //Length: 8
	}

	internal bool stripAdditionalLightOffVariants
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool stripShadowsOffVariants
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public RenderingFeatures supportedRenderingFeatures
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public virtual bool supportsGPUOcclusion
	{
		 get { } //Length: 8
	}

	public GraphicsDeviceType[] unsupportedGraphicsDeviceTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool useDepthPriming
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static ScriptableRenderer() { }

	public ScriptableRenderer(ScriptableRendererData data) { }

	internal void AddRenderPasses(ref RenderingData renderingData) { }

	private protected int AdjustAndGetScreenMSAASamples(RenderGraph renderGraph, bool intermediateTexturesAreSampledAsTextures) { }

	internal void BeginRenderGraphXRRendering(RenderGraph renderGraph) { }

	private static void CalculateBillboardProperties(in Matrix4x4 worldToCameraMatrix, out Vector3 billboardTangent, out Vector3 billboardNormal, out float cameraXZAngle) { }

	internal void CalculateSplitEventRange(RenderPassEvent startInjectionPoint, RenderPassEvent targetEvent, out RenderPassEvent startEvent, out RenderPassEvent splitEvent, out RenderPassEvent endEvent) { }

	private static void ClearRenderingState(IBaseCommandBuffer cmd) { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	internal void DrawRenderGraphGizmos(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle color, in TextureHandle depth, GizmoSubset gizmoSubset) { }

	internal void DrawRenderGraphWireOverlay(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle color) { }

	internal void EndRenderGraphXRRendering(RenderGraph renderGraph) { }

	public void EnqueuePass(ScriptableRenderPass pass) { }

	internal void FinishRenderGraphRendering(CommandBuffer cmd) { }

	public virtual void FinishRendering(CommandBuffer cmd) { }

	protected List<ScriptableRenderPass> get_activeRenderPassQueue() { }

	[CompilerGenerated]
	internal DebugHandler get_DebugHandler() { }

	internal ContextContainer get_frameData() { }

	[CompilerGenerated]
	internal string get_name() { }

	protected List<ScriptableRendererFeature> get_rendererFeatures() { }

	[CompilerGenerated]
	internal bool get_stripAdditionalLightOffVariants() { }

	[CompilerGenerated]
	internal bool get_stripShadowsOffVariants() { }

	[CompilerGenerated]
	public RenderingFeatures get_supportedRenderingFeatures() { }

	public virtual bool get_supportsGPUOcclusion() { }

	[CompilerGenerated]
	public GraphicsDeviceType[] get_unsupportedGraphicsDeviceTypes() { }

	[CompilerGenerated]
	internal bool get_useDepthPriming() { }

	protected static ClearFlag GetCameraClearFlag(ref CameraData cameraData) { }

	protected static ClearFlag GetCameraClearFlag(UniversalCameraData cameraData) { }

	private void InitRenderGraphFrame(RenderGraph renderGraph) { }

	private void InternalFinishRenderingCommon(CommandBuffer cmd, bool resolveFinalTarget) { }

	internal bool IsSceneFilteringEnabled(Camera camera) { }

	public virtual void OnBeginRenderGraphFrame() { }

	public virtual void OnEndRenderGraphFrame() { }

	internal virtual void OnFinishRenderGraphRendering(CommandBuffer cmd) { }

	internal void OnPreCullRenderPasses(in CameraData cameraData) { }

	internal virtual void OnRecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context) { }

	internal void ProcessVFXCameraCommand(RenderGraph renderGraph) { }

	internal void RecordCustomRenderGraphPasses(RenderGraph renderGraph, RenderPassEvent injectionPoint) { }

	internal void RecordCustomRenderGraphPasses(RenderGraph renderGraph, RenderPassEvent startInjectionPoint, RenderPassEvent endInjectionPoint) { }

	internal void RecordCustomRenderGraphPassesInEventRange(RenderGraph renderGraph, RenderPassEvent eventStart, RenderPassEvent eventEnd) { }

	internal void RecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context) { }

	internal virtual void ReleaseRenderTargets() { }

	[CompilerGenerated]
	internal void set_name(string value) { }

	[CompilerGenerated]
	internal void set_stripAdditionalLightOffVariants(bool value) { }

	[CompilerGenerated]
	internal void set_stripShadowsOffVariants(bool value) { }

	[CompilerGenerated]
	public void set_supportedRenderingFeatures(RenderingFeatures value) { }

	[CompilerGenerated]
	public void set_unsupportedGraphicsDeviceTypes(GraphicsDeviceType[] value) { }

	[CompilerGenerated]
	internal void set_useDepthPriming(bool value) { }

	internal static void SetCameraMatrices(RasterCommandBuffer cmd, UniversalCameraData cameraData, bool setInverseMatrices, bool isTargetFlipped) { }

	private void SetEditorTarget(RenderGraph renderGraph) { }

	private void SetPerCameraBillboardProperties(RasterCommandBuffer cmd, UniversalCameraData cameraData) { }

	private void SetPerCameraClippingPlaneProperties(RasterCommandBuffer cmd, in UniversalCameraData cameraData, bool isTargetFlipped) { }

	private void SetPerCameraShaderVariables(RasterCommandBuffer cmd, UniversalCameraData cameraData, Vector2Int cameraTargetSizeCopy, bool isTargetFlipped) { }

	private static void SetShaderTimeValues(IBaseCommandBuffer cmd, float time, float deltaTime, float smoothDeltaTime) { }

	public virtual void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData) { }

	internal void SetupRenderGraphCameraProperties(RenderGraph renderGraph, in TextureHandle target) { }

	internal static void SortStable(List<ScriptableRenderPass> list) { }

	public virtual int SupportedCameraStackingTypes() { }

	protected internal virtual bool SupportsCameraNormals() { }

	protected internal virtual bool SupportsCameraOpaque() { }

	public bool SupportsCameraStackingType(CameraRenderType cameraRenderType) { }

	protected internal virtual bool SupportsMotionVectors() { }

	internal virtual void UpdateSupportedRenderingFeatures() { }

}

