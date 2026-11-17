namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct RegisterNewMeshesJob : T
{
	[ReadOnly]
	public NativeArray<EntityId> instanceIDs; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<BatchMeshID> batchMeshIDs; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<GPUDrivenMeshData> meshDatas; //Field offset: 0x20
	[ReadOnly]
	public NativeArray<int> subMeshOffsets; //Field offset: 0x30
	[ReadOnly]
	public NativeArray<GPUDrivenSubMesh> subMeshBuffer; //Field offset: 0x40
	[WriteOnly]
	public ParallelWriter<EntityId, MeshInfo> meshMap; //Field offset: 0x50

	public void Execute(int index) { }

}

