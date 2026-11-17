namespace UnityEngine.Rendering;

internal class LODGroupDataSystem : IEnumerable<T>
{
	private NativeList<LODGroupData> m_LODGroupData; //Field offset: 0x10
	private NativeParallelHashMap<EntityId, GPUInstanceIndex> m_LODGroupDataHash; //Field offset: 0x18
	private NativeList<LODGroupCullingData> m_LODGroupCullingData; //Field offset: 0x28
	private NativeList<GPUInstanceIndex> m_FreeLODGroupDataHandles; //Field offset: 0x30
	private int m_CrossfadedRendererCount; //Field offset: 0x38
	private bool m_SupportDitheringCrossFade; //Field offset: 0x3C

	public int activeLodGroupCount
	{
		 get { } //Length: 96
	}

	public int crossfadedRendererCount
	{
		 get { } //Length: 8
	}

	public NativeList<LODGroupCullingData> lodGroupCullingData
	{
		 get { } //Length: 8
	}

	public NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash
	{
		 get { } //Length: 12
	}

	public LODGroupDataSystem(bool supportDitheringCrossFade) { }

	public void Dispose() { }

	public void FreeLODGroups(NativeArray<EntityId> destroyedLODGroupsID) { }

	public int get_activeLodGroupCount() { }

	public int get_crossfadedRendererCount() { }

	public NativeList<LODGroupCullingData> get_lodGroupCullingData() { }

	public NativeParallelHashMap<EntityId, GPUInstanceIndex> get_lodGroupDataHash() { }

	public NativeArray<GPUInstanceIndex> GetOrAllocateInstances(in LODGroupUpdateBatch updateBatch, Allocator allocator) { }

	public void UpdateLODGroupData(in LODGroupUpdateBatch updateBatch, NativeArray<GPUInstanceIndex> instances) { }

	public void UpdateLODGroupTransforms(in LODGroupUpdateBatch updateBatch) { }

}

