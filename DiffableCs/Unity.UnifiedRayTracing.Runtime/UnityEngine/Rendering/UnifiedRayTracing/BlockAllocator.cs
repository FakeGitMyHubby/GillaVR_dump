namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct BlockAllocator : PlayFabRequestEvent<DeleteGoogleRequest>
{
	public struct Block
	{
		public static readonly Block Invalid; //Field offset: 0x0
		public int offset; //Field offset: 0x0
		public int count; //Field offset: 0x4

		private static Block() { }

	}

	private struct VertexBufferAttribInfo
	{
		public GraphicsBuffer buffer; //Field offset: 0x0
		public int stride; //Field offset: 0x8
		public int offset; //Field offset: 0xC
		public int byteCount; //Field offset: 0x10

		public bool valid
		{
			 get { } //Length: 16
		}

		public bool get_valid() { }

	}

	private int m_FreeElementCount; //Field offset: 0x0
	private int m_MaxElementCount; //Field offset: 0x4
	private NativeList<Block> m_freeBlocks; //Field offset: 0x8
	private NativeList<Block> m_usedBlocks; //Field offset: 0x10
	private NativeList<int> m_freeSlots; //Field offset: 0x18

	public int allocatedSize
	{
		 get { } //Length: 12
	}

	public int capacity
	{
		 get { } //Length: 8
	}

	public int freeBlocks
	{
		 get { } //Length: 96
	}

	public int freeElementsCount
	{
		 get { } //Length: 8
	}

	public Allocation Allocate(int elementCounts) { }

	private int CalculateGeometricGrowthCapacity(int desiredNewCapacity, int maxAllowedNewCapacity) { }

	public void Dispose() { }

	public void FreeAllocation(in Allocation allocation) { }

	public int get_allocatedSize() { }

	public int get_capacity() { }

	public int get_freeBlocks() { }

	public int get_freeElementsCount() { }

	public bool GetExpectedGrowthToFitAllocation(int elementCounts, int maxAllowedCapacity, out int newCapacity) { }

	public int Grow(int newDesiredCapacity, int maxAllowedCapacity = null) { }

	public Allocation GrowAndAllocate(int elementCounts, out int oldCapacity, out int newCapacity) { }

	public Allocation GrowAndAllocate(int elementCounts, int maxAllowedCapacity, out int oldCapacity, out int newCapacity) { }

	public void Initialize(int maxElementCounts) { }

	private int MergeBlockFrontBack(int freeBlockId) { }

	public Allocation[] SplitAllocation(in Allocation allocation, int count) { }

}

