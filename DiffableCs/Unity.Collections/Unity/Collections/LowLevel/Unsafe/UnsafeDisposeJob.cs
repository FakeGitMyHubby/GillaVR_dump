namespace Unity.Collections.LowLevel.Unsafe;

[BurstCompile]
internal struct UnsafeDisposeJob : Func<AndroidAxis, string>
{
	[NativeDisableUnsafePtrRestriction]
	public void* Ptr; //Field offset: 0x0
	public AllocatorHandle Allocator; //Field offset: 0x8

	public void Execute() { }

}

