namespace Unity.Collections;

public struct AllocatorHelper`1 : T
{
	private readonly T* m_allocator; //Field offset: 0x0
	private AllocatorHandle m_backingAllocator; //Field offset: 0x0

	public T Allocator
	{
		 get { } //Length: 44
	}

	public AllocatorHelper`1(AllocatorHandle backingAllocator, bool isGlobal = null, int globalIndex = null) { }

	public void Dispose() { }

	public T get_Allocator() { }

}

