namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeParallelMultiHashMap`2 : T, List<GameCertificateReferenceParams>, T, List<GameObject>
{
	public struct Enumerator : T, List<GCHandle>, T
	{
		internal UnsafeParallelMultiHashMap<T, TValueEQ> hashmap; //Field offset: 0x0
		internal T key; //Field offset: 0x0
		internal bool isFirst; //Field offset: 0x0
		private TValueEQ value; //Field offset: 0x0
		private NativeParallelMultiHashMapIterator<T> iterator; //Field offset: 0x0

		public TValueEQ Current
		{
			 get { } //Length: 140
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 296
		}

		public void Dispose() { }

		public TValueEQ get_Current() { }

		public Enumerator<T, TValueEQ> GetEnumerator() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct KeyValueEnumerator : List<GUIContent>, T, List<GUILayoutEntry>
	{
		internal UnsafeParallelHashMapDataEnumerator m_Enumerator; //Field offset: 0x0

		public KeyValue<TKey, TValue> Current
		{
			 get { } //Length: 120
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		public void Dispose() { }

		public KeyValue<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct ParallelWriter
	{
		internal UnsafeParallelHashMapData* m_Buffer; //Field offset: 0x0
		internal int m_ThreadIndex; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 24
		}

		public void Add(TKey key, TValue item) { }

		public void Add(TKey key, TValue item, int threadIndexOverride) { }

		public int get_Capacity() { }

	}

	public struct ReadOnly : T, List<FrameTimeSample>
	{
		internal UnsafeParallelHashMap<T, bool> m_Data; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 120
		}

		public bool IsCreated
		{
			 get { } //Length: 120
		}

		public bool IsEmpty
		{
			 get { } //Length: 240
		}

		internal ReadOnly(ref UnsafeParallelHashSet<T> data) { }

		public bool Contains(T item) { }

		public int Count() { }

		public int get_Capacity() { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public Enumerator<T> GetEnumerator() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x0
	internal UnsafeParallelHashMapData* m_Buffer; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 24
		 set { } //Length: 176
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		 get { } //Length: 144
	}

	public UnsafeParallelMultiHashMap`2(int capacity, AllocatorHandle allocator) { }

	public void Add(TKey key, TValue item) { }

	public ParallelWriter<TKey, TValue> AsParallelWriter() { }

	public ReadOnly<TKey, TValue> AsReadOnly() { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public int Count() { }

	public int CountValuesForKey(TKey key) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public KeyValueEnumerator<TKey, TValue> GetEnumerator() { }

	public NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

	public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

	public NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

	public Enumerator<TKey, TValue> GetValuesForKey(TKey key) { }

	public void Remove(NativeParallelMultiHashMapIterator<TKey> it) { }

	public void Remove(TKey key, T value) { }

	public int Remove(TKey key) { }

	public void set_Capacity(int value) { }

	public bool SetValue(TValue item, NativeParallelMultiHashMapIterator<TKey> it) { }

	private IEnumerator<KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetFirstValue(TKey key, out TValue item, out NativeParallelMultiHashMapIterator<TKey> it) { }

	public bool TryGetNextValue(out TValue item, ref NativeParallelMultiHashMapIterator<TKey> it) { }

}

