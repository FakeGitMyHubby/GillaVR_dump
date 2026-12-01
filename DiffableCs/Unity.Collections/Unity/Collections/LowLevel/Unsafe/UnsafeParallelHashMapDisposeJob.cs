namespace Unity.Collections.LowLevel.Unsafe;

internal struct UnsafeParallelHashMapDisposeJob : T
{
	public UnsafeParallelHashMapData* Data; //Field offset: 0x0
	public AllocatorHandle Allocator; //Field offset: 0x8

	public void Execute() { }

}

