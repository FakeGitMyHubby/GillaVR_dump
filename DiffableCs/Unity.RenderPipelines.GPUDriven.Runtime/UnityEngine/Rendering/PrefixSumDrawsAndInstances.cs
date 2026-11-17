namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct PrefixSumDrawsAndInstances : IEnumerable<U>
{
	[ReadOnly]
	public NativeList<DrawRange> drawRanges; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<int> drawBatchIndices; //Field offset: 0x8
	[ReadOnly]
	public NativeArray<int> batchBinAllocOffsets; //Field offset: 0x18
	[ReadOnly]
	public NativeArray<int> batchBinCounts; //Field offset: 0x28
	[ReadOnly]
	public NativeArray<int> binVisibleInstanceCounts; //Field offset: 0x38
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<int> batchDrawCommandOffsets; //Field offset: 0x48
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<int> binVisibleInstanceOffsets; //Field offset: 0x58
	[NativeDisableUnsafePtrRestriction]
	public NativeArray<BatchCullingOutputDrawCommands> cullingOutput; //Field offset: 0x68
	[ReadOnly]
	public IndirectBufferLimits indirectBufferLimits; //Field offset: 0x78
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	public NativeArray<IndirectBufferAllocInfo> indirectBufferAllocInfo; //Field offset: 0x80
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	public NativeArray<int> indirectAllocationCounters; //Field offset: 0x90

	public void Execute() { }

}

