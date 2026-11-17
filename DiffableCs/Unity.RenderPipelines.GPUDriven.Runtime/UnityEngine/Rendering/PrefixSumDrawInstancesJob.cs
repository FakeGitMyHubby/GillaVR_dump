namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct PrefixSumDrawInstancesJob : T
{
	[ReadOnly]
	public NativeParallelHashMap<RangeKey, int> rangeHash; //Field offset: 0x0
	public NativeList<DrawRange> drawRanges; //Field offset: 0x10
	public NativeList<DrawBatch> drawBatches; //Field offset: 0x18
	public NativeArray<int> drawBatchIndices; //Field offset: 0x20

	public void Execute() { }

}

