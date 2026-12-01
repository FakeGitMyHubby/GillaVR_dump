namespace UnityEngine.Rendering;

internal class WorldProcessor : List<UsingEntry>
{
	private GPUDrivenProcessor m_GPUDrivenProcessor; //Field offset: 0x10
	private ObjectDispatcher m_ObjectDispatcher; //Field offset: 0x18
	private InstanceDataSystem m_InstanceDataSystem; //Field offset: 0x20
	private InstanceCullingBatcher m_Batcher; //Field offset: 0x28
	private MeshRendererProcessor m_MeshRendererProcessor; //Field offset: 0x30
	private LODGroupProcessor m_LODGroupProcessor; //Field offset: 0x38
	private NativeList<MeshRendererUpdateBatch> m_MeshRendererUpdateBatches; //Field offset: 0x40
	private NativeList<LODGroupUpdateBatch> m_LODGroupUpdateBatches; //Field offset: 0x48
	private NativeList<NativeArray<EntityId>> m_MeshRendererDeletionBatches; //Field offset: 0x50
	private NativeList<NativeArray<EntityId>> m_LODGroupDeletionBatches; //Field offset: 0x58

	public LODGroupProcessor lodDGroupProcessor
	{
		 get { } //Length: 8
	}

	public MeshRendererProcessor meshRendererProcessor
	{
		 get { } //Length: 8
	}

	public WorldProcessor() { }

	public void ClassifyMaterials(NativeArray<EntityId> allChangedMaterials, NativeArray<EntityId> allDestroyedMaterials, out NativeList<EntityId> unsupportedMaterials, out NativeList<EntityId> changedMaterials, out NativeList<EntityId> destroyedMaterials, out NativeList<GPUDrivenMaterialData> changedMaterialDatas, Allocator allocator) { }

	private void ClearUpdateBatches() { }

	public void Dispose() { }

	public NativeList<EntityId> FindOnlyUsedMeshes(NativeArray<EntityId> changedMeshes, Allocator allocator) { }

	private NativeList<EntityId> FindUnsupportedRenderers(NativeArray<EntityId> unsupportedMaterials, Allocator allocator) { }

	public LODGroupProcessor get_lodDGroupProcessor() { }

	public MeshRendererProcessor get_meshRendererProcessor() { }

	public void Initialize(GPUDrivenProcessor gpuDrivenProcessor, ObjectDispatcher objectDispatcher, GPUResidentContext context) { }

	private void ProcessUpdateBatches() { }

	public void PushLODGroupDeletionBatch(NativeArray<NativeArray<EntityId>> batches) { }

	public void PushLODGroupUpdateBatches(NativeArray<LODGroupUpdateBatch> batches) { }

	public void PushMeshRendererDeletionBatch(NativeArray<NativeArray<EntityId>> batches) { }

	public void PushMeshRendererUpdateBatches(NativeArray<MeshRendererUpdateBatch> batches) { }

	public void Update() { }

}

