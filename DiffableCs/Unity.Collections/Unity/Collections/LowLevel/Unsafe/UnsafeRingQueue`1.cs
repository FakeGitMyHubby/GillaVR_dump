namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeRingQueue`1 : T, List<GillaDoor>
{
	public const int MaxCapacity = null; //Field offset: 0x0
	public TKey* Ptr; //Field offset: 0x0
	public AllocatorHandle Allocator; //Field offset: 0x0
	internal readonly int m_Capacity; //Field offset: 0x0
	internal int m_Filled; //Field offset: 0x0
	internal int m_Write; //Field offset: 0x0
	internal int m_Read; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 8
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public UnsafeRingQueue`1(TKey* ptr, int capacity) { }

	public UnsafeRingQueue`1(int capacity, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	internal static UnsafeRingQueue<TKey>* Alloc(AllocatorHandle allocator) { }

	public TKey Dequeue() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

	public void Enqueue(TKey value) { }

	internal static void Free(UnsafeRingQueue<TKey>* data) { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public int get_Length() { }

	private static void ThrowQueueEmpty() { }

	private static void ThrowQueueFull() { }

	public bool TryDequeue(out TKey item) { }

	private bool TryDequeueInternal(out TKey item) { }

	public bool TryEnqueue(TKey value) { }

	private bool TryEnqueueInternal(TKey value) { }

}

