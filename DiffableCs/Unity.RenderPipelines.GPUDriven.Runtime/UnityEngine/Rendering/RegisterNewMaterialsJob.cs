namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct RegisterNewMaterialsJob : IEnumerable<TSource>
{
	[ReadOnly]
	public NativeArray<EntityId> instanceIDs; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<GPUDrivenMaterial> materials; //Field offset: 0x10
	[WriteOnly]
	public ParallelWriter<EntityId, GPUDrivenMaterial> materialMap; //Field offset: 0x20

	public void Execute(int index) { }

}

