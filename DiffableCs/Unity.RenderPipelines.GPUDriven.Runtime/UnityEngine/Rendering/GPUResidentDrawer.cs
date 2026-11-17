namespace UnityEngine.Rendering;

[BurstCompile]
public class GPUResidentDrawer
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public int index; //Field offset: 0x10

		public <>c__DisplayClass41_0() { }

		internal bool <AddOcclusionContextDataRow>b__0() { }

		internal object <AddOcclusionContextDataRow>b__1() { }

		internal object <AddOcclusionContextDataRow>b__2() { }

		internal object <AddOcclusionContextDataRow>b__3() { }

	}

	internal const bool EnableValidation = null; //Field offset: 0x0
	internal const bool EnableDeepValidation = null; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <MaintainContext>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <ForceOcclusion>k__BackingField; //Field offset: 0x1
	private static GPUResidentDrawer s_Instance; //Field offset: 0x8
	private static uint s_InstanceVersion; //Field offset: 0x10
	internal static Action<bool, bool> initializedChanged; //Field offset: 0x18
	private nint m_ContextIntPtr; //Field offset: 0x10
	private GPUResidentDrawerSettings m_Settings; //Field offset: 0x18
	private InternalGPUResidentDrawerSettings m_InternalSettings; //Field offset: 0x30
	internal GPUDrivenProcessor m_GPUDrivenProcessor; //Field offset: 0x50
	internal ObjectDispatcher m_ObjectDispatcher; //Field offset: 0x58
	internal InstanceDataSystem m_InstanceDataSystem; //Field offset: 0x60
	internal LODGroupDataSystem m_LODGroupDataSystem; //Field offset: 0x68
	internal InstanceCuller m_Culler; //Field offset: 0x70
	internal OcclusionCullingCommon m_OcclusionCullingCommon; //Field offset: 0x78
	internal InstanceCullingBatcher m_Batcher; //Field offset: 0x80
	internal GPUResidentContext m_GRDContext; //Field offset: 0x88
	internal SpeedTreeWindGPUDataUpdater m_SpeedTreeWindGPUDataUpdater; //Field offset: 0x90
	internal WorldProcessor m_WorldProcessor; //Field offset: 0x98
	private DebugDisplayGPUResidentDrawer m_DebugDisplaySettings; //Field offset: 0xA0

	internal static DebugDisplayGPUResidentDrawer debugDisplaySettings
	{
		 get { } //Length: 88
	}

	internal static bool ForceOcclusion
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		 set { } //Length: 80
	}

	internal static bool MaintainContext
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		 set { } //Length: 80
	}

	internal GPUResidentDrawerSettings settings
	{
		 get { } //Length: 20
	}

	internal GPUResidentDrawer(in GPUResidentDrawerSettings settings) { }

	internal GPUResidentDrawer(in GPUResidentDrawerSettings settings, in InternalGPUResidentDrawerSettings internalSettings) { }

	private static void Cleanup() { }

	private void CullerUpdateFrame() { }

	internal void Dispose() { }

	internal static DebugDisplayGPUResidentDrawer get_debugDisplaySettings() { }

	[CompilerGenerated]
	internal static bool get_ForceOcclusion() { }

	[CompilerGenerated]
	internal static bool get_MaintainContext() { }

	internal GPUResidentDrawerSettings get_settings() { }

	internal static DebugRendererBatcherStats GetDebugStats() { }

	internal static DefaultGPUComponents GetDefaultGPUComponents() { }

	internal static GPUResidentDrawerSettings GetGlobalSettingsFromRPAsset() { }

	internal static NativeReference<GPUArchetypeManager> GetGPUArchetypeManager() { }

	internal static ReadOnly GetInstanceDataBuffer() { }

	internal static uint GetInstanceVersion() { }

	private void InsertIntoPlayerLoop() { }

	public static void InstanceOcclusionTest(RenderGraph renderGraph, in OcclusionCullingSettings settings, ReadOnlySpan<SubviewOcclusionTest> subviewOcclusionTests) { }

	internal static bool IsEnabledFromSettings() { }

	internal static bool IsForcedOnViaCommandLine() { }

	internal static bool IsGPUResidentDrawerSupportedBySRP(GPUResidentDrawerSettings settings, out string message, out LogType severity) { }

	internal static bool IsInitialized() { }

	public static bool IsInstanceOcclusionCullingEnabled() { }

	internal static bool IsOcclusionForcedOnViaCommandLine() { }

	internal static bool IsProjectSupported(out string message, out LogType severity) { }

	internal static bool IsProjectSupported() { }

	internal static void LogMessage(string message, LogType severity) { }

	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera) { }

	private void OnBeginContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	private void OnEndCameraRendering(ScriptableRenderContext context, Camera camera) { }

	private void OnEndContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	private void OnFinishedCulling(nint customCullingResult) { }

	private void OnPostCullBeginCameraRendering(RenderRequestBatcherContext context) { }

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	public static void OnSetupAmbientProbe() { }

	public static void PostCullBeginCameraRendering(RenderRequestBatcherContext context) { }

	private void PostPostLateUpdate() { }

	private static void PostPostLateUpdateStatic() { }

	internal static void PushLODGroupDeletionBatches(NativeArray<NativeArray<EntityId>> batches) { }

	internal static void PushLODGroupUpdateBatches(NativeArray<LODGroupUpdateBatch> batches) { }

	internal static void PushMeshRendererDeletionBatches(NativeArray<NativeArray<EntityId>> batches) { }

	internal static void PushMeshRendererUpdateBatches(NativeArray<MeshRendererUpdateBatch> batches) { }

	internal static GPUInstanceDataBufferReadback<T> ReadbackInstanceDataBuffer() { }

	private static void Recreate(GPUResidentDrawerSettings settings) { }

	internal static void Reinitialize() { }

	public static void ReinitializeIfNeeded() { }

	private void RemoveFromPlayerLoop() { }

	public static void RenderDebugOccluderOverlay(RenderGraph renderGraph, DebugDisplayGPUResidentDrawer debugSettings, Vector2 screenPos, float maxHeight, TextureHandle colorBuffer) { }

	public static void RenderDebugOcclusionTestOverlay(RenderGraph renderGraph, DebugDisplayGPUResidentDrawer debugSettings, EntityId viewID, TextureHandle colorBuffer) { }

	[CompilerGenerated]
	internal static void set_ForceOcclusion(bool value) { }

	[CompilerGenerated]
	internal static void set_MaintainContext(bool value) { }

	private void UpdateAmbientProbeAndGPUBuffer(bool forceUpdate) { }

	public static void UpdateInstanceOccluders(RenderGraph renderGraph, in OccluderParameters occluderParameters, ReadOnlySpan<OccluderSubviewUpdate> occluderSubviewUpdates) { }

}

