namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct FindMaterialDrawInstancesJob : IEnumerable<TSource>
{
	public const int k_MaxBatchSize = null; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<uint> materialsSorted; //Field offset: 0x0
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[ReadOnly]
	public NativeList<DrawInstance> drawInstances; //Field offset: 0x10
	[WriteOnly]
	public ParallelWriter<int> outDrawInstanceIndicesWriter; //Field offset: 0x18

	public void Execute(int startIndex, int count) { }

}

