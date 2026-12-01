namespace Unity.Collections;

public struct NativeRingQueue`1 : List<ValueTuple<SkinnedMeshRenderer, int, int>>, T
{
	public const int MaxCapacity = null; //Field offset: 0x0
	internal UnsafeRingQueue<T>* m_RingQueue; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 120
	}

	public bool IsCreated
	{
		 get { } //Length: 140
	}

	public bool IsEmpty
	{
		 get { } //Length: 136
	}

	public int Length
	{
		 get { } //Length: 120
	}

	public NativeRingQueue`1(int capacity, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	private void CheckRead() { }

	private void CheckWrite() { }

	public T Dequeue() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Enqueue(T value) { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public int get_Length() { }

	public bool TryDequeue(out T item) { }

	public bool TryEnqueue(T value) { }

}

