namespace UnityEngine.Rendering;

internal struct RegisterNewMeshesJob : List<LensFlareCompInfo>
{
	public NativeArray<EntityId> instanceIDs; //Field offset: 0x0
	public NativeArray<BatchMeshID> batchMeshIDs; //Field offset: 0x10
	public NativeArray<GPUDrivenMeshData> meshDatas; //Field offset: 0x20
	public NativeArray<int> subMeshOffsets; //Field offset: 0x30
	public NativeArray<GPUDrivenSubMesh> subMeshBuffer; //Field offset: 0x40
	public ParallelWriter<EntityId, MeshInfo> meshMap; //Field offset: 0x50

	public void Execute(int index) { }

}

