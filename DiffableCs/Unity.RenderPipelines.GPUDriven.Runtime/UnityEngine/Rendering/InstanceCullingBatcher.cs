namespace UnityEngine.Rendering;

internal class InstanceCullingBatcher : IEnumerable<TSource>
{
	private GPUResidentContext m_GRDContext; //Field offset: 0x10
	private InstanceDataSystem m_InstanceDataSystem; //Field offset: 0x18
	private LODGroupDataSystem m_LODGroupDataSystem; //Field offset: 0x20
	private CPUDrawInstanceData m_DrawInstanceData; //Field offset: 0x28
	private BatchRendererGroup m_BRG; //Field offset: 0x30
	private OnCullingCompleteCallback m_OnCompleteCallback; //Field offset: 0x38
	private NativeParallelHashMap<GPUArchetypeHandle, BatchID> m_BatchIDs; //Field offset: 0x40
	private NativeParallelHashMap<EntityId, GPUDrivenMaterial> m_MaterialMap; //Field offset: 0x50
	private NativeParallelHashMap<EntityId, MeshInfo> m_MeshMap; //Field offset: 0x60
	private int m_CachedInstanceDataBufferLayoutVersion; //Field offset: 0x70
	private NativeArray<BatchMeshID> m_TempBatchMeshIDs; //Field offset: 0x78
	private NativeHashSet<EntityId> m_TempChangedMeshIDs; //Field offset: 0x88

	public NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap
	{
		 get { } //Length: 12
	}

	public NativeParallelHashMap<EntityId, MeshInfo> meshMap
	{
		 get { } //Length: 12
	}

	public InstanceCullingBatcher() { }

	private BatchID AddBatch(GPUArchetypeHandle archetype) { }

	public void BuildBatches(NativeArray<InstanceHandle> instances) { }

	public void DestroyDrawInstances(NativeArray<InstanceHandle> instances) { }

	public void DestroyMaterials(NativeArray<EntityId> destroyedInstanceIDs) { }

	public void DestroyMeshes(NativeArray<EntityId> destroyedInstanceIDs) { }

	public void Dispose() { }

	public NativeParallelHashMap<EntityId, GPUDrivenMaterial> get_materialMap() { }

	public NativeParallelHashMap<EntityId, MeshInfo> get_meshMap() { }

	public CPUDrawInstanceData GetDrawInstanceData() { }

	public void Initialize(GPUResidentContext grdContext, in GPUResidentDrawerSettings settings, OnFinishedCulling onFinishedCulling, OnCullingCompleteCallback onCompleteCallback = null) { }

	private void OnFetchMeshesDataForRegistration(NativeArray<EntityId> meshIDs, NativeArray<GPUDrivenMeshData> meshDatas, NativeArray<int> subMeshOffsets, NativeArray<GPUDrivenSubMesh> subMeshes) { }

	private void OnFetchMeshesDataForUpdate(NativeArray<EntityId> meshIDs, NativeArray<GPUDrivenMeshData> meshDatas, NativeArray<int> subMeshOffsets, NativeArray<GPUDrivenSubMesh> subMeshBuffer) { }

	public JobHandle OnPerformCulling(BatchRendererGroup rendererGroup, BatchCullingContext context, BatchCullingOutput cullingOutput, nint userContext) { }

	public void RegisterAndBuildBatches(NativeArray<InstanceHandle> instances, in MeshRendererUpdateBatch updateBatch) { }

	private void RegisterMaterials(JaggedSpan<EntityId> materials) { }

	private void RegisterMeshes(JaggedSpan<EntityId> meshIDs) { }

	private void UpdateInstanceDataBufferLayoutVersion() { }

	public NativeHashSet<EntityId> UpdateMaterialData(NativeArray<EntityId> materials, NativeArray<GPUDrivenMaterialData> materialDatas, Allocator allocator) { }

	public NativeHashSet<EntityId> UpdateMeshData(NativeArray<EntityId> meshIDs, Allocator allocator) { }

}

