namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeHashMap`2 : List<EasingFunction>, T, List<EntityId>, T
{
	internal struct Enumerator
	{
		internal HashMapHelper<TValue>* m_Data; //Field offset: 0x0
		internal int m_Index; //Field offset: 0x0
		internal int m_BucketIndex; //Field offset: 0x0
		internal int m_NextIndex; //Field offset: 0x0

		internal Enumerator(HashMapHelper<TValue>* data) { }

		internal KVPair<TValue, TValue> GetCurrent() { }

		internal TValue GetCurrentKey() { }

		internal bool MoveNext() { }

		internal void Reset() { }

	}

	public struct Enumerator : T, List<DropdownMenuItem>, T
	{
		internal Enumerator<TKey> m_Enumerator; //Field offset: 0x0

		public KVPair<TKey, TKey> Current
		{
			 get { } //Length: 48
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 136
		}

		public void Dispose() { }

		public KVPair<TKey, TKey> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal HashMapHelper<TKey> m_Data; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 8
		 set { } //Length: 72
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
		 get { } //Length: 80
		 set { } //Length: 188
	}

	public UnsafeHashMap`2(int initialCapacity, AllocatorHandle allocator) { }

	public void Add(TKey key, TValue item) { }

	public ReadOnly<TKey, TValue> AsReadOnly() { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public int get_Capacity() { }

	public int get_Count() { }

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

	private IEnumerator<KVPair<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.KVPair<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowAtMaxCapacity() { }

	private void ThrowKeyAlreadyAdded(TKey key) { }

	private void ThrowKeyNotPresent(TKey key) { }

	public void TrimExcess() { }

	public bool TryAdd(TKey key, TValue item) { }

	public bool TryGetValue(TKey key, out TValue item) { }

}

