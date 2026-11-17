namespace Fusion.Statistics;

public struct FusionAllocatorMemorySnapshot
{
	public int TotalBytesFree; //Field offset: 0x0
	public int TotalBytesUsed; //Field offset: 0x4
	public int TotalFreeBlocks; //Field offset: 0x8
	public int TotalBlocks; //Field offset: 0xC
	public int[] BucketFullBlocksCount; //Field offset: 0x10
	public int[] BucketAllocatedSegmentsCount; //Field offset: 0x18
	public int[] BucketFreeSegmentsCount; //Field offset: 0x20
	public int[] BucketSegmentCapacity; //Field offset: 0x28
	public int[] BucketUsedSegmentsCount; //Field offset: 0x30

}

