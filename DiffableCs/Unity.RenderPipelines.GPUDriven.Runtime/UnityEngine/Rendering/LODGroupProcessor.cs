namespace UnityEngine.Rendering;

internal class LODGroupProcessor
{
	private GPUDrivenProcessor m_GPUDrivenProcessor; //Field offset: 0x10
	private LODGroupDataSystem m_LODGroupDataSystem; //Field offset: 0x18

	public LODGroupProcessor(GPUDrivenProcessor gpuDrivenProcessor, GPUResidentContext context) { }

	public void DestroyInstances(NativeArray<EntityId> destroyedIDs) { }

	public void ProcessGameObjectChanges(NativeArray<EntityId> changedLODGroups, bool transformOnly) { }

	private void ProcessGameObjectUpdateBatch(in GPUDrivenLODGroupData inputData) { }

	public void ProcessUpdateBatch(in LODGroupUpdateBatch updateBatch) { }

}

