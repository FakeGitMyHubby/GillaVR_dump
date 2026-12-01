namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeHashSet`1 : T, List<EntityKey>, T, List<EntityKey>
{
	public struct Enumerator : List<EntityId>, T, List<EntityKey>
	{
		internal Enumerator<TKey> m_Enumerator; //Field offset: 0x0

		public TKey Current
		{
			 get { } //Length: 104
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 296
		}

		public void Dispose() { }

		public TKey get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct ReadOnly : List<DynamicStandbyThreshold>, T
	{
		internal HashMapHelper<TKey> m_Data; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 8
		}

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsCreated
		{
			 get { } //Length: 52
		}

		public bool IsEmpty
		{
			 get { } //Length: 100
		}

		public TValue Item
		{
			 get { } //Length: 92
		}

		internal ReadOnly(ref HashMapHelper<TKey> data) { }

		public bool ContainsKey(TKey key) { }

		public int get_Capacity() { }

		public int get_Count() { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public TValue get_Item(TKey key) { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		public NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

		public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

		public NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

		private IEnumerator<KVPair<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.KVPair<TKey,TValue>>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public bool TryGetValue(TKey key, out TValue item) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal HashMapHelper<T> m_Data; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public bool IsCreated
	{
		 get { } //Length: 120
	}

	public bool IsEmpty
	{
		 get { } //Length: 240
	}

	public UnsafeHashSet`1(int initialCapacity, AllocatorHandle allocator) { }

	public bool Add(T item) { }

	public ReadOnly<T> AsReadOnly() { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public Enumerator<T> GetEnumerator() { }

	public bool Remove(T item) { }

	public void set_Capacity(int value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

	public void TrimExcess() { }

	public bool TryAdd(T item) { }

}

