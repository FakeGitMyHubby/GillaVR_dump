namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct BuildDrawListsJob : IEnumerable<TSource>
{
	public const int k_IntsPerCacheLine = null; //Field offset: 0x0
	[ReadOnly]
	public NativeParallelHashMap<DrawKey, int> batchHash; //Field offset: 0x0
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[ReadOnly]
	public NativeList<DrawInstance> drawInstances; //Field offset: 0x10
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[ReadOnly]
	public NativeList<DrawBatch> drawBatches; //Field offset: 0x18
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<int> internalDrawIndex; //Field offset: 0x20
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<int> drawInstanceIndices; //Field offset: 0x30

	public void Execute(int index) { }

	private static int IncrementCounter(int* counter) { }

}

