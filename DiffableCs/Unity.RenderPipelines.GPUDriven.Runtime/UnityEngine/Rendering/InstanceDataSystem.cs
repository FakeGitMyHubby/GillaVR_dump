namespace UnityEngine.Rendering;

internal class InstanceDataSystem : List<DebugExecutionItem>
{
	private sealed class <>c__DisplayClass5_0
	{
		public NativeArray<T> localData; //Field offset: 0x0
		public int errorCount; //Field offset: 0x0

		public <>c__DisplayClass5_0() { }

		internal void <Load>b__0(AsyncGPUReadbackRequest req) { }

	}

	private struct CalculateInterpolatedLightAndOcclusionProbesBatchJob : List<BrickChunkAlloc>
	{
		public const int k_CalculatedProbesPerBatch = null; //Field offset: 0x0
		public int probesCount; //Field offset: 0x0
		public LightProbesQuery lightProbesQuery; //Field offset: 0x8
		public NativeArray<Vector3> queryPostitions; //Field offset: 0x18
		public NativeArray<int> compactTetrahedronCache; //Field offset: 0x28
		public NativeArray<SphericalHarmonicsL2> probesSphericalHarmonics; //Field offset: 0x38
		public NativeArray<Vector4> probesOcclusion; //Field offset: 0x48

		public void Execute(int index) { }

	}

	private struct GetVisibleNonProcessedTreeInstancesJob : List<DebugExecutionItem>
	{
		public const int MaxBatchSize = null; //Field offset: 0x0
		public RenderWorld renderWorld; //Field offset: 0x0
		public ParallelBitArray compactedVisibilityMasks; //Field offset: 0x1D0
		public bool becomeVisible; //Field offset: 0x1F0
		public ParallelBitArray processedBits; //Field offset: 0x1F8
		public NativeArray<EntityId> renderers; //Field offset: 0x218
		public NativeArray<InstanceHandle> instances; //Field offset: 0x228
		public UnsafeAtomicCounter32 atomicTreeInstancesCount; //Field offset: 0x238

		public void Execute(int startIndex, int count) { }

	}

	private static class InstanceTransformUpdateIDs
	{
		public static readonly int _TransformUpdateQueueCount; //Field offset: 0x0
		public static readonly int _TransformUpdateOutputL2WVec4Offset; //Field offset: 0x4
		public static readonly int _TransformUpdateOutputW2LVec4Offset; //Field offset: 0x8
		public static readonly int _TransformUpdateOutputPrevL2WVec4Offset; //Field offset: 0xC
		public static readonly int _TransformUpdateOutputPrevW2LVec4Offset; //Field offset: 0x10
		public static readonly int _BoundingSphereOutputVec4Offset; //Field offset: 0x14
		public static readonly int _TransformUpdateDataQueue; //Field offset: 0x18
		public static readonly int _TransformUpdateIndexQueue; //Field offset: 0x1C
		public static readonly int _BoundingSphereDataQueue; //Field offset: 0x20
		public static readonly int _OutputTransformBuffer; //Field offset: 0x24
		public static readonly int _ProbeUpdateQueueCount; //Field offset: 0x28
		public static readonly int _SHUpdateVec4Offset; //Field offset: 0x2C
		public static readonly int _ProbeUpdateDataQueue; //Field offset: 0x30
		public static readonly int _ProbeOcclusionUpdateDataQueue; //Field offset: 0x34
		public static readonly int _ProbeUpdateIndexQueue; //Field offset: 0x38
		public static readonly int _OutputProbeBuffer; //Field offset: 0x3C

		private static InstanceTransformUpdateIDs() { }

	}

	private static class InstanceWindDataUpdateIDs
	{
		public static readonly int _WindDataQueueCount; //Field offset: 0x0
		public static readonly int _WindDataUpdateIndexQueue; //Field offset: 0x4
		public static readonly int _WindDataBuffer; //Field offset: 0x8
		public static readonly int _WindParamAddressArray; //Field offset: 0xC
		public static readonly int _WindHistoryParamAddressArray; //Field offset: 0x10

		private static InstanceWindDataUpdateIDs() { }

	}

	private struct MotionUpdateJob : List<CellStreamingRequest>
	{
		public int queueWriteBase; //Field offset: 0x0
		public RenderWorld renderWorld; //Field offset: 0x8
		public UnsafeAtomicCounter32 atomicUpdateQueueCount; //Field offset: 0x1D8
		public NativeArray<InstanceHandle> transformUpdateInstanceQueue; //Field offset: 0x1E0

		public void Execute(int chunk_index) { }

	}

	private struct ProbesUpdateJob : T
	{
		public const int MaxBatchSize = null; //Field offset: 0x0
		public NativeArray<InstanceHandle> instances; //Field offset: 0x0
		public RenderWorld renderWorld; //Field offset: 0x10
		public UnsafeAtomicCounter32 atomicProbesQueueCount; //Field offset: 0x1E0
		public NativeArray<InstanceHandle> probeInstanceQueue; //Field offset: 0x1E8
		public NativeArray<int> compactTetrahedronCache; //Field offset: 0x1F8
		public NativeArray<Vector3> probeQueryPosition; //Field offset: 0x208

		public void Execute(int startIndex, int count) { }

	}

	private struct QueryRendererInstancesJob : List<ActionMapConfig>
	{
		public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
		public NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap; //Field offset: 0x10
		public JaggedSpan<EntityId> jaggedRenderers; //Field offset: 0x20
		public NativeArray<InstanceHandle> instances; //Field offset: 0x40
		public UnsafeAtomicCounter32 atomicNonFoundInstancesCount; //Field offset: 0x50

		public void Execute(int jobIndex) { }

	}

	private struct QuerySortedMeshInstancesJob : T
	{
		public const int MaxBatchSize = null; //Field offset: 0x0
		public RenderWorld renderWorld; //Field offset: 0x0
		public NativeArray<EntityId> sortedMeshes; //Field offset: 0x1D0
		public NativeList<InstanceHandle> instances; //Field offset: 0x1E0

		public void Execute(int startIndex, int count) { }

	}

	private struct ScatterTetrahedronCacheIndicesJob : T
	{
		public NativeArray<InstanceHandle> probeInstances; //Field offset: 0x0
		public NativeArray<int> compactTetrahedronCache; //Field offset: 0x10
		public RenderWorld renderWorld; //Field offset: 0x20

		public void Execute(int index) { }

	}

	private struct TransformUpdateJob : List<BrickChunkAlloc>
	{
		public const int MaxBatchSize = null; //Field offset: 0x0
		public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
		public NativeArray<InstanceHandle> instances; //Field offset: 0x10
		public JaggedSpan<float4x4> jaggedLocalToWorldMatrices; //Field offset: 0x20
		public JaggedSpan<float4x4> jaggedPrevLocalToWorldMatrices; //Field offset: 0x40
		public bool initialize; //Field offset: 0x60
		public bool enableBoundingSpheres; //Field offset: 0x61
		public UnsafeAtomicCounter32 atomicTransformQueueCount; //Field offset: 0x68
		public RenderWorld renderWorld; //Field offset: 0x70
		public NativeArray<InstanceHandle> transformUpdateInstanceQueue; //Field offset: 0x240
		public NativeArray<TransformUpdatePacket> transformUpdateDataQueue; //Field offset: 0x250
		public NativeArray<float4> boundingSpheresDataQueue; //Field offset: 0x260

		public void Execute(int jobIndex) { }

	}

	private struct UpdateCompactedInstanceVisibilityJob : T
	{
		public const int MaxBatchSize = null; //Field offset: 0x0
		public ParallelBitArray compactedVisibilityMasks; //Field offset: 0x0
		public RenderWorld renderWorld; //Field offset: 0x20

		public void Execute(int startIndex, int count) { }

	}

	private struct UpdateRendererInstancesJob : T
	{
		public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
		public MeshRendererUpdateBatch updateBatch; //Field offset: 0x10
		public NativeArray<InstanceHandle> instances; //Field offset: 0x240
		public NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataMap; //Field offset: 0x250
		public RenderWorld renderWorld; //Field offset: 0x260

		public void Execute(int jobIndex) { }

	}

	private NativeReference<GPUArchetypeManager> m_ArchetypeManager; //Field offset: 0x10
	private DefaultGPUComponents m_DefaultGPUComponents; //Field offset: 0x20
	private GPUInstanceDataBuffer m_InstanceDataBuffer; //Field offset: 0x80
	private InstanceAllocators m_InstanceAllocators; //Field offset: 0x88
	private RenderWorld m_RenderWorld; //Field offset: 0xE0
	private NativeParallelHashMap<EntityId, InstanceHandle> m_RendererToInstanceMap; //Field offset: 0x2B0
	private GPUCapacityResizingPolicy m_GPUResizingPolicy; //Field offset: 0x2C0
	private CommandBuffer m_CmdBuffer; //Field offset: 0x2C8
	private ComputeShader m_TransformUpdateCS; //Field offset: 0x2D0
	private ComputeShader m_WindDataUpdateCS; //Field offset: 0x2D8
	private int m_TransformInitKernel; //Field offset: 0x2E0
	private int m_TransformUpdateKernel; //Field offset: 0x2E4
	private int m_MotionUpdateKernel; //Field offset: 0x2E8
	private int m_ProbeUpdateKernel; //Field offset: 0x2EC
	private int m_LODUpdateKernel; //Field offset: 0x2F0
	private int m_WindDataCopyHistoryKernel; //Field offset: 0x2F4
	private ComputeBuffer m_UpdateIndexQueueBuffer; //Field offset: 0x2F8
	private ComputeBuffer m_ProbeUpdateDataQueueBuffer; //Field offset: 0x300
	private ComputeBuffer m_ProbeOcclusionUpdateDataQueueBuffer; //Field offset: 0x308
	private ComputeBuffer m_TransformUpdateDataQueueBuffer; //Field offset: 0x310
	private ComputeBuffer m_BoundingSpheresUpdateDataQueueBuffer; //Field offset: 0x318
	private bool m_EnableBoundingSpheres; //Field offset: 0x320
	private readonly int[] m_ScratchWindParamAddressArray; //Field offset: 0x328
	private Action onGPUBufferLayoutChanged; //Field offset: 0x330

	public event Action onGPUBufferLayoutChanged
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public NativeReference<GPUArchetypeManager> archetypeManager
	{
		 get { } //Length: 12
	}

	public ReadOnly<MetadataValue> componentsMetadata
	{
		 get { } //Length: 20
	}

	public DefaultGPUComponents defaultGPUComponents
	{
		 get { } //Length: 8
	}

	public GPUInstanceDataBuffer gpuBuffer
	{
		 get { } //Length: 8
	}

	public GraphicsBufferHandle gpuBufferHandle
	{
		 get { } //Length: 44
	}

	public int gpuBufferLayoutVersion
	{
		 get { } //Length: 24
	}

	public bool hasBoundingSpheres
	{
		 get { } //Length: 8
	}

	public NativeArray<InstanceHandle> indexToHandle
	{
		 get { } //Length: 88
	}

	public RenderWorld renderWorld
	{
		 get { } //Length: 8
	}

	public int totalTreeCount
	{
		 get { } //Length: 88
	}

	public InstanceDataSystem(int instancesCPUCapacity, bool enableBoundingSpheres, GPUResidentDrawerResources resources, GPUCapacityResizingPolicy gpuResizingPolicy = null) { }

	private static float3 AABBRotateExtents(float3 extents, float3 m0, float3 m1, float3 m2) { }

	public static AABB AABBTransform(float4x4 transform, AABB localBounds) { }

	public void add_onGPUBufferLayoutChanged(Action value) { }

	public void AddCameras(NativeArray<EntityId> cameraIDs) { }

	public void AllocateNewInstances(JaggedSpan<EntityId> jaggedInstanceIDs, NativeArray<InstanceHandle> instances, NativeArray<GPUArchetypeHandle> archetypes, int newInstancesCount) { }

	public void AllocOrGPUReallocInstances(JaggedSpan<EntityId> jaggedInstanceIDs, NativeArray<InstanceHandle> instances, NativeArray<GPUArchetypeHandle> archetypes, int newInstancesCount) { }

	public bool AreAllAllocatedInstancesValid() { }

	private static int AtomicAddLengthNoResize(in NativeList<TData> list, int count) { }

	public GPUInstanceUploadData CreateInstanceUploadData(GPUComponentHandle component, int capacity, Allocator allocator) { }

	public GPUInstanceUploadData CreateInstanceUploadData(NativeArray<GPUComponentHandle> components, int capacity, Allocator allocator) { }

	public GPUInstanceUploadData CreateInstanceUploadData(GPUComponentSet componentSet, int capacity, Allocator allocator) { }

	private void DispatchMotionUpdateCommand(int motionQueueCount, NativeArray<InstanceHandle> transformInstanceQueue) { }

	private void DispatchProbeUpdateCommand(int queueCount, NativeArray<InstanceHandle> probeInstanceQueue, NativeArray<SphericalHarmonicsL2> probeUpdateDataQueue, NativeArray<Vector4> probeOcclusionUpdateDataQueue) { }

	private void DispatchTransformUpdateCommand(bool initialize, int transformQueueCount, NativeArray<InstanceHandle> transformInstanceQueue, NativeArray<TransformUpdatePacket> updateDataQueue, NativeArray<float4> boundingSphereUpdateDataQueue) { }

	private void DispatchWindDataCopyHistoryCommand(NativeArray<GPUInstanceIndex> gpuIndices) { }

	public void Dispose() { }

	public void EnsureGPUInstanceDataBufferLayout() { }

	private void EnsureIndexQueueBufferCapacity(int capacity) { }

	private void EnsureProbeBuffersCapacity(int capacity) { }

	private void EnsureTransformBuffersCapacity(int capacity) { }

	public void FreeInstances(NativeArray<InstanceHandle> instances) { }

	public NativeReference<GPUArchetypeManager> get_archetypeManager() { }

	public ReadOnly<MetadataValue> get_componentsMetadata() { }

	public DefaultGPUComponents get_defaultGPUComponents() { }

	public GPUInstanceDataBuffer get_gpuBuffer() { }

	public GraphicsBufferHandle get_gpuBufferHandle() { }

	public int get_gpuBufferLayoutVersion() { }

	public bool get_hasBoundingSpheres() { }

	public NativeArray<InstanceHandle> get_indexToHandle() { }

	public RenderWorld get_renderWorld() { }

	public int get_totalTreeCount() { }

	public int GetGPUArchetypeAliveInstancesCount(GPUArchetypeHandle archetype) { }

	public GPUComponentDesc GetGPUComponentDesc(GPUComponentHandle component) { }

	public void GetVisibleTreeInstances(in ParallelBitArray compactedVisibilityMasks, in ParallelBitArray processedBits, NativeList<EntityId> visibeTreeRenderers, NativeList<InstanceHandle> visibeTreeInstances, bool becomeVisibleOnly, out int becomeVisibeTreeInstancesCount) { }

	private void HandleInstancesAllocations(InstanceAllocatorVariant allocVariant, JaggedSpan<EntityId> jaggedInstanceIDs, NativeArray<InstanceHandle> instances, NativeArray<GPUArchetypeHandle> archetypes, int newInstancesCount) { }

	public void InitializeInstanceTransforms(NativeArray<InstanceHandle> instances, JaggedSpan<float4x4> jaggedLocalToWorldMatrices, JaggedSpan<float4x4> jaggedPrevLocalToWorldMatrices, bool anyInstanceUseBlendProbes) { }

	private void InterpolateProbesAndUpdateTetrahedronCache(int queueCount, NativeArray<InstanceHandle> probeUpdateInstanceQueue, NativeArray<int> compactTetrahedronCache, NativeArray<Vector3> probeQueryPosition, NativeArray<SphericalHarmonicsL2> probeUpdateDataQueue, NativeArray<Vector4> probeOcclusionUpdateDataQueue) { }

	public void QueryInstanceGPUIndices(NativeArray<InstanceHandle> instances, NativeArray<GPUInstanceIndex> gpuIndices) { }

	public void QueryRendererInstances(JaggedSpan<EntityId> jaggedRenderers, NativeArray<InstanceHandle> instances, UnsafeAtomicCounter32 notFoundInstancesCount = null) { }

	public void QueryRendererInstances(NativeArray<EntityId> renderers, NativeArray<InstanceHandle> instances, UnsafeAtomicCounter32 notFoundInstancesCount = null) { }

	public GPUInstanceDataBufferReadback<TData> ReadbackInstanceDataBuffer() { }

	public void ReallocateExistingGPUInstances(NativeArray<InstanceHandle> instances, NativeArray<GPUArchetypeHandle> archetypes) { }

	public void remove_onGPUBufferLayoutChanged(Action value) { }

	public void RemoveCameras(NativeArray<EntityId> cameraIDs) { }

	private JobHandle ScheduleInterpolateProbesAndUpdateTetrahedronCache(int queueCount, NativeArray<InstanceHandle> probeUpdateInstanceQueue, NativeArray<int> compactTetrahedronCache, NativeArray<Vector3> probeQueryPosition, NativeArray<SphericalHarmonicsL2> probeUpdateDataQueue, NativeArray<Vector4> probeOcclusionUpdateDataQueue) { }

	public JobHandle ScheduleQueryRendererInstancesJob(NativeArray<EntityId> renderers, NativeArray<InstanceHandle> instances) { }

	public JobHandle ScheduleQueryRendererInstancesJob(JaggedSpan<EntityId> jaggedRenderers, NativeArray<InstanceHandle> instances, UnsafeAtomicCounter32 notFoundInstancesCount = null) { }

	public JobHandle ScheduleQuerySortedMeshInstancesJob(NativeArray<EntityId> sortedMeshes, NativeList<InstanceHandle> instances) { }

	public int TrimGPUAllocatorLength(GPUArchetypeHandle archetype) { }

	public void UpdateAllInstanceProbes() { }

	public void UpdateInstanceData(NativeArray<InstanceHandle> instances, in MeshRendererUpdateBatch updateBatch, NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataMap) { }

	public void UpdateInstanceMotions() { }

	private void UpdateInstanceMotionsDataInternal() { }

	private void UpdateInstanceProbesData(NativeArray<InstanceHandle> instances) { }

	public void UpdateInstanceTransforms(NativeArray<InstanceHandle> instances, JaggedSpan<float4x4> jaggedLocalToWorldMatrices, bool anyInstanceUseBlendProbes) { }

	private void UpdateInstanceTransformsData(bool initialize, NativeArray<InstanceHandle> instances, JaggedSpan<float4x4> jaggedLocalToWorldMatrices, JaggedSpan<float4x4> jaggedPrevLocalToWorldMatrices, bool anyInstanceUseBlendProbes) { }

	public void UpdateInstanceWindDataHistory(NativeArray<GPUInstanceIndex> gpuIndices) { }

	public void UpdatePerFrameInstanceVisibility(in ParallelBitArray compactedVisibilityMasks) { }

	public void UploadDataToGPU(NativeArray<InstanceHandle> instances, GraphicsBuffer uploadBuffer, in GPUInstanceUploadData uploadData) { }

	public void UploadDataToGPU(NativeArray<GPUInstanceIndex> gpuIndices, GraphicsBuffer uploadBuffer, in GPUInstanceUploadData uploadData) { }

	public void ValidateTotalTreeCount() { }

}

