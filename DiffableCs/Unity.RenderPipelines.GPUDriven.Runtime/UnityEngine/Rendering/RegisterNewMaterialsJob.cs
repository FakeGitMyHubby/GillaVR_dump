namespace UnityEngine.Rendering;

internal struct RegisterNewMaterialsJob : T
{
	public NativeArray<EntityId> instanceIDs; //Field offset: 0x0
	public NativeArray<GPUDrivenMaterial> materials; //Field offset: 0x10
	public ParallelWriter<EntityId, GPUDrivenMaterial> materialMap; //Field offset: 0x20

	public void Execute(int index) { }

}

