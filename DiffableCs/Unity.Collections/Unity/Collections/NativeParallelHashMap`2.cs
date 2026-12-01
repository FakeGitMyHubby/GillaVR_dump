namespace Unity.Collections;

public struct NativeParallelHashMap`2 : T, List<ValueTuple<Vector3, Vector3>>, T, List<ValueTuple<Vector4, bool>>
{
	public struct ParallelWriter
	{
		public UnsafeList<U>* ListData; //Field offset: 0x0

		public void* Ptr
		{
			 get { } //Length: 24
		}

		internal ParallelWriter(UnsafeList<U>* listData) { }

		public void AddNoResize(U value) { }

		public void AddRangeNoResize(void* ptr, int count) { }

		public void AddRangeNoResize(ReadOnlySpan<U> roSpan) { }

		public void AddRangeNoResize(UnsafeList<U> list) { }

		public void AddRangeNoResize(NativeList<U> list) { }

		public void* get_Ptr() { }

	}

	public struct ParallelWriter
	{
		internal ParallelWriter<TKey, TValue> m_Writer; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 56
		}

		public int m_ThreadIndex
		{
			 get { } //Length: 8
		}

		public int ThreadIndex
		{
			 get { } //Length: 8
		}

		public void Add(TKey key, TValue item) { }

		public void Add(TKey key, TValue item, int threadIndexOverride) { }

		public int get_Capacity() { }

		public int get_m_ThreadIndex() { }

		public int get_ThreadIndex() { }

		public bool TryAdd(TKey key, TValue item) { }

		public bool TryAdd(TKey key, TValue item, int threadIndexOverride) { }

	}

	public struct ReadOnly : List<ValueTuple<Vector2, Vector2>>, T
	{
		internal UnsafeParallelHashMap<TKey, TValue> m_HashMapData; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 56
		}

		public bool IsCreated
		{
			 get { } //Length: 52
		}

		public bool IsEmpty
		{
			 get { } //Length: 168
		}

		public TValue Item
		{
			 get { } //Length: 116
		}

		internal ReadOnly(UnsafeParallelHashMap<TKey, TValue> hashMapData) { }

		private void CheckRead() { }

		public bool ContainsKey(TKey key) { }

		public int Count() { }

		public int get_Capacity() { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public TValue get_Item(TKey key) { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		public NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

		public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

		public NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

		private IEnumerator<KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private void ThrowKeyNotPresent(TKey key) { }

		public bool TryGetValue(TKey key, out TValue item) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal UnsafeParallelHashMap<TKey, TValue> m_HashMapData; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 56
		 set { } //Length: 72
	}

	public bool IsCreated
	{
		 get { } //Length: 52
	}

	public bool IsEmpty
	{
		 get { } //Length: 168
	}

	public TValue Item
	{
		 get { } //Length: 112
		 set { } //Length: 108
	}

	public NativeParallelHashMap`2(int capacity, AllocatorHandle allocator) { }

	public void Add(TKey key, TValue item) { }

	public ParallelWriter<TKey, TValue> AsParallelWriter() { }

	public ReadOnly<TKey, TValue> AsReadOnly() { }

	private void CheckRead() { }

	private void CheckWrite() { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public int Count() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public TValue get_Item(TKey key) { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	public NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

	public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

	public NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

	public bool Remove(TKey key) { }

	public void set_Capacity(int value) { }

	public void set_Item(TKey key, TValue value) { }

	private IEnumerator<KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowAtMaxCapacity() { }

	private static void ThrowKeyAlreadyAdded(TKey key) { }

	private void ThrowKeyNotPresent(TKey key) { }

	public bool TryAdd(TKey key, TValue item) { }

	public bool TryGetValue(TKey key, out TValue item) { }

}

