namespace Unity.Collections.LowLevel.Unsafe;

internal struct UnsafeDisposeJob : T
{
	public void* Ptr; //Field offset: 0x0
	public AllocatorHandle Allocator; //Field offset: 0x8

	public void Execute() { }

}

