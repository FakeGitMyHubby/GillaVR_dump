namespace UnityEngine.Rendering;

internal struct PrefixSumDrawsAndInstances : T
{
	public NativeList<DrawRange> drawRanges; //Field offset: 0x0
	public NativeArray<int> drawBatchIndices; //Field offset: 0x8
	public NativeArray<int> batchBinAllocOffsets; //Field offset: 0x18
	public NativeArray<int> batchBinCounts; //Field offset: 0x28
	public NativeArray<int> binVisibleInstanceCounts; //Field offset: 0x38
	public NativeArray<int> batchDrawCommandOffsets; //Field offset: 0x48
	public NativeArray<int> binVisibleInstanceOffsets; //Field offset: 0x58
	public NativeArray<BatchCullingOutputDrawCommands> cullingOutput; //Field offset: 0x68
	public IndirectBufferLimits indirectBufferLimits; //Field offset: 0x78
	public NativeArray<IndirectBufferAllocInfo> indirectBufferAllocInfo; //Field offset: 0x80
	public NativeArray<int> indirectAllocationCounters; //Field offset: 0x90

	public void Execute() { }

}

