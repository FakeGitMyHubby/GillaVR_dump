namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeParallelHashMap`2 : T, List<FontAsset>, T, List<FontAsset>
{
	public struct ParallelWriter
	{
		public readonly T** Ptr; //Field offset: 0x0
		public UnsafeList<nint>* ListData; //Field offset: 0x0

		internal ParallelWriter(T** ptr, UnsafeList<nint>* listData) { }

		public void AddNoResize(T* value) { }

		public void AddRangeNoResize(T** ptr, int count) { }

		public void AddRangeNoResize(UnsafePtrList<T> list) { }

	}

	public struct ParallelWriter
	{
		internal UnsafeParallelHashMapData* m_Buffer; //Field offset: 0x0
		internal int m_ThreadIndex; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 24
		}

		public int ThreadIndex
		{
			 get { } //Length: 8
		}

		public void Add(TKey key, TValue item) { }

		public void Add(TKey key, TValue item, int threadIndexOverride) { }

		public int get_Capacity() { }

		public int get_ThreadIndex() { }

		public bool TryAdd(TKey key, TValue item) { }

		public bool TryAdd(TKey key, TValue item, int threadIndexOverride) { }

	}

	public struct ReadOnly : List<Experiment>, T
	{
		internal UnsafeParallelHashMap<TValue, TKey> m_HashMapData; //Field offset: 0x0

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

		public TKey Item
		{
			 get { } //Length: 116
		}

		internal ReadOnly(UnsafeParallelHashMap<TValue, TKey> hashMapData) { }

		public bool ContainsKey(TValue key) { }

		public int Count() { }

		public int get_Capacity() { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public TKey get_Item(TValue key) { }

		public Enumerator<TValue, TKey> GetEnumerator() { }

		public NativeArray<TValue> GetKeyArray(AllocatorHandle allocator) { }

		public NativeKeyValueArrays<TValue, TKey> GetKeyValueArrays(AllocatorHandle allocator) { }

		public NativeArray<TKey> GetValueArray(AllocatorHandle allocator) { }

		private IEnumerator<KeyValue<TValue, TKey>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private void ThrowKeyNotPresent(TValue key) { }

		public bool TryGetValue(TValue key, out TKey item) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x0
	internal UnsafeParallelHashMapData* m_Buffer; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 24
		 set { } //Length: 116
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		 get { } //Length: 64
	}

	public TValue Item
	{
		 get { } //Length: 88
		 set { } //Length: 304
	}

	public UnsafeParallelHashMap`2(int capacity, AllocatorHandle allocator) { }

	public void Add(TKey key, TValue item) { }

	public ParallelWriter<TKey, TValue> AsParallelWriter() { }

	public ReadOnly<TKey, TValue> AsReadOnly() { }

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

	internal static void ThrowKeyAlreadyAdded(in TKey key) { }

	public bool TryAdd(TKey key, TValue item) { }

	public bool TryGetValue(TKey key, out TValue item) { }

}

