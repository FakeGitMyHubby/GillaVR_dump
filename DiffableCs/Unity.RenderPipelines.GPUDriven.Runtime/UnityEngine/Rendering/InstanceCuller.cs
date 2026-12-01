namespace UnityEngine.Rendering;

internal class InstanceCuller : List<OptionData>
{
	private struct AnimatedFadeData
	{
		public EntityId cameraID; //Field offset: 0x0
		public JobHandle jobHandle; //Field offset: 0x8

	}

	private class InstanceOcclusionTestPassData
	{
		public GPUResidentContext grdContext; //Field offset: 0x10
		public OcclusionCullingSettings settings; //Field offset: 0x18
		public InstanceOcclusionTestSubviewSettings subviewSettings; //Field offset: 0x28
		public OccluderHandles occluderHandles; //Field offset: 0x3C
		public IndirectBufferContextHandles bufferHandles; //Field offset: 0x58

		public InstanceOcclusionTestPassData() { }

	}

	internal struct Request
	{
		public UnsafeList<Info> info; //Field offset: 0x0
		public AsyncGPUReadbackRequest readback; //Field offset: 0x18

	}

	private static class ShaderIDs
	{
		public static readonly int InstanceOcclusionCullerShaderVariables; //Field offset: 0x0
		public static readonly int _DrawInfo; //Field offset: 0x4
		public static readonly int _InstanceInfo; //Field offset: 0x8
		public static readonly int _DispatchArgs; //Field offset: 0xC
		public static readonly int _DrawArgs; //Field offset: 0x10
		public static readonly int _InstanceIndices; //Field offset: 0x14
		public static readonly int _InstanceDataBuffer; //Field offset: 0x18
		public static readonly int _OccluderDepthPyramid; //Field offset: 0x1C
		public static readonly int _OcclusionDebugCounters; //Field offset: 0x20

		private static ShaderIDs() { }

	}

	private NativeParallelHashMap<int, AnimatedFadeData> m_LODParamsToCameraID; //Field offset: 0x10
	private ParallelBitArray m_CompactedVisibilityMasks; //Field offset: 0x20
	private JobHandle m_CompactedVisibilityMasksJobsHandle; //Field offset: 0x40
	private IndirectBufferContextStorage m_IndirectStorage; //Field offset: 0x50
	private OcclusionTestComputeShader m_OcclusionTestShader; //Field offset: 0xD8
	private int m_ResetDrawArgsKernel; //Field offset: 0xF8
	private int m_CopyInstancesKernel; //Field offset: 0xFC
	private int m_CullInstancesKernel; //Field offset: 0x100
	private DebugRendererBatcherStats m_DebugStats; //Field offset: 0x108
	private InstanceCullerSplitDebugArray m_SplitDebugArray; //Field offset: 0x110
	private InstanceOcclusionEventDebugArray m_OcclusionEventDebugArray; //Field offset: 0x130
	private ProfilingSampler m_ProfilingSampleInstanceOcclusionTest; //Field offset: 0x188
	private NativeArray<InstanceOcclusionCullerShaderVariables> m_ShaderVariables; //Field offset: 0x190
	private ComputeBuffer m_ConstantBuffer; //Field offset: 0x1A0
	private CommandBuffer m_CommandBuffer; //Field offset: 0x1A8

	public InstanceCuller() { }

	private void AddOcclusionCullingDispatch(ComputeCommandBuffer cmd, in OcclusionCullingSettings settings, in InstanceOcclusionTestSubviewSettings subviewSettings, in IndirectBufferContextHandles bufferHandles, in OccluderHandles occluderHandles, GPUResidentContext grdContext) { }

	private JobHandle AnimateCrossFades(in RenderWorld renderWorld, in BatchCullingContext context, out PerCameraInstanceData perCameraInstanceData, out bool hasAnimatedCrossfade) { }

	private int ComputeWorstCaseDrawCommandCount(in BatchCullingContext cc, BinningConfig binningConfig, CPUDrawInstanceData drawInstanceData) { }

	public JobHandle CreateCullJobTree(in BatchCullingContext context, BatchCullingOutput cullingOutput, in RenderWorld renderWorld, in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in ReadOnly instanceDataBuffer, NativeList<LODGroupCullingData> lodGroupCullingData, CPUDrawInstanceData drawInstanceData, NativeParallelHashMap<GPUArchetypeHandle, BatchID> batchIDs, float smallMeshScreenPercentage, OcclusionCullingCommon occlusionCullingCommon, in IncludeExcludeListFilter includeExcludeListFilter) { }

	public void Dispose() { }

	private void DisposeCompactVisibilityMasks() { }

	private void DisposeSceneViewHiddenBits() { }

	internal void EnsureValidOcclusionTestResults(EntityId viewID) { }

	private void FlushDebugCounters() { }

	public ParallelBitArray GetCompactedVisibilityMasks(bool syncCullingJobs) { }

	internal void Initialize(GPUResidentDrawerResources resources, DebugRendererBatcherStats debugStats = null) { }

	public void InstanceOccludersUpdated(EntityId viewID, int subviewMask, OcclusionCullingCommon occlusionCullingCommon) { }

	public void InstanceOcclusionTest(RenderGraph renderGraph, in OcclusionCullingSettings settings, ReadOnlySpan<SubviewOcclusionTest> subviewOcclusionTests, GPUResidentContext grdContext) { }

	public void OnBeginCameraRendering(Camera camera) { }

	private void OnBeginSceneViewCameraRendering() { }

	public void OnEndCameraRendering(Camera camera) { }

	private void OnEndSceneViewCameraRendering() { }

	private JobHandle ScheduleCompactedVisibilityMaskJob(in RenderWorld renderWorld, NativeArray<byte> rendererVisibilityMasks, JobHandle cullingJobHandle) { }

	private JobHandle ScheduleFrustumCullingJob(in BatchCullingContext context, in RenderWorld renderWorld, in NativeParallelHashMap<EntityId, MeshInfo> meshMap, NativeList<LODGroupCullingData> lodGroupCullingData, in BinningConfig binningConfig, float smallMeshScreenPercentage, OcclusionCullingCommon occlusionCullingCommon, in IncludeExcludeListFilter includeExcludeListFilter, NativeArray<byte> rendererVisibilityMasks, NativeArray<byte> rendererMeshLodSettings, NativeArray<byte> rendererCrossFadeValues) { }

	public void UpdateFrame(int cameraCount) { }

}

