namespace UnityEngine.UIElements.Unmanaged;

internal struct UnmanagedDataStore : TValue
{
	private struct Chunk
	{
		[NativeDisableUnsafePtrRestriction]
		public byte* Buffer; //Field offset: 0x0

	}

	internal struct ComponentDataStore : T
	{
		public readonly MemoryLabel MemoryLabel; //Field offset: 0x0
		public int Size; //Field offset: 0x10
		public int ComponentCountPerChunk; //Field offset: 0x14
		public int ChunkCount; //Field offset: 0x18
		[NativeDisableUnsafePtrRestriction]
		private Chunk* m_Chunks; //Field offset: 0x20

		public ComponentDataStore(int size, MemoryLabel allocLabel) { }

		public void Dispose() { }

		public byte* GetComponentDataPtr(int index) { }

		public void ResizeCapacity(int capacity) { }

	}

	internal class EqualityComparer : TValue
	{

		public EqualityComparer() { }

		public bool Equals(UnmanagedDataHandle x, UnmanagedDataHandle y) { }

		public int GetHashCode(UnmanagedDataHandle handle) { }

	}

	private readonly MemoryLabel m_MemoryLabel; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	private Data* m_Data; //Field offset: 0x10

	public UnmanagedDataStore(UnmanagedComponentType[] components, ReadOnlySpan<MemoryLabel> labels, int initialCapacity, Allocator allocator) { }

	private UnmanagedDataHandle Allocate(byte** data, int count) { }

	public UnmanagedDataHandle Allocate(in T0 component0, in T1 component1) { }

	public UnmanagedDataHandle Allocate(in T0 component0, in T1 component1, in T2 component2, in T3 component3, in T4 component4) { }

	public void Dispose() { }

	public bool Exists(in UnmanagedDataHandle handle) { }

	public void Free(in UnmanagedDataHandle handle) { }

	[IsReadOnly]
	internal void* GetComponentDataPtr(int index, int componentIndex) { }

	private static int GetNextFreeIndex(ComponentDataStore* ptr, int index) { }

	private void IncreaseCapacity() { }

	private static void* ResizeArray(void* fromPtr, long fromCount, long toCount, long size, int align, MemoryLabel label) { }

	private void ResizeCapacity(int capacity) { }

	private static void SetNextFreeIndex(ComponentDataStore* ptr, int index, int value) { }

}

