namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeScratchAllocator
{
	private void* m_Pointer; //Field offset: 0x0
	private int m_LengthInBytes; //Field offset: 0x8
	private readonly int m_CapacityInBytes; //Field offset: 0xC

	public UnsafeScratchAllocator(void* ptr, int capacityInBytes) { }

	public void* Allocate(int sizeInBytes, int alignmentInBytes) { }

	public void* Allocate(int count = null) { }

	private void CheckAllocationDoesNotExceedCapacity(ulong requestedSize) { }

}

