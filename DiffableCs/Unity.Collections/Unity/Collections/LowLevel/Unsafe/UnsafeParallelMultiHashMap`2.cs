namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerTypeProxy(typeof(UnsafeParallelMultiHashMapDebuggerTypeProxy`2))]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
public struct UnsafeParallelMultiHashMap`2 : Func<EdgeLookup, Edge>, T, Func<Event, EventBase>, T
{
	public struct Enumerator : Func<DropdownMenuAction, Status>, T, Func<DropdownMenuAction, Status>
	{
		internal UnsafeParallelMultiHashMap<TKey, TValue> hashmap; //Field offset: 0x0
		internal TKey key; //Field offset: 0x0
		internal bool isFirst; //Field offset: 0x0
		private TValue value; //Field offset: 0x0
		private NativeParallelMultiHashMapIterator<TKey> iterator; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 140
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 296
		}

		public void Dispose() { }

		public TValue get_Current() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct KeyValueEnumerator : T, Func<DynamicMetaObject, DynamicMetaObject>, T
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

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
	public struct ParallelWriter
	{
		[NativeDisableUnsafePtrRestriction]
		internal UnsafeParallelHashMapData* m_Buffer; //Field offset: 0x0
		[NativeSetThreadIndex]
		internal int m_ThreadIndex; //Field offset: 0x0

		public int Capacity
		{
			[IsReadOnly]
			 get { } //Length: 24
		}

		public void Add(TKey key, TValue item) { }

		public void Add(TKey key, TValue item, int threadIndexOverride) { }

		[IsReadOnly]
		public int get_Capacity() { }

	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public struct ReadOnly : Func<DictionaryEntry, KeyValuePair<TKey, TValue>>, T
	{
		internal UnsafeParallelHashMap<T, bool> m_Data; //Field offset: 0x0

		public int Capacity
		{
			[IsReadOnly]
			 get { } //Length: 120
		}

		public bool IsCreated
		{
			[IsReadOnly]
			 get { } //Length: 120
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 240
		}

		internal ReadOnly(ref UnsafeParallelHashSet<T> data) { }

		[IsReadOnly]
		public bool Contains(T item) { }

		[IsReadOnly]
		public int Count() { }

		[IsReadOnly]
		public int get_Capacity() { }

		[IsReadOnly]
		public bool get_IsCreated() { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		[IsReadOnly]
		public Enumerator<T> GetEnumerator() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[IsReadOnly]
		public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal UnsafeParallelHashMapData* m_Buffer; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 24
		 set { } //Length: 176
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 144
	}

	public UnsafeParallelMultiHashMap`2(int capacity, AllocatorHandle allocator) { }

	public void Add(TKey key, TValue item) { }

	public ParallelWriter<TKey, TValue> AsParallelWriter() { }

	public ReadOnly<TKey, TValue> AsReadOnly() { }

	public void Clear() { }

	[IsReadOnly]
	public bool ContainsKey(TKey key) { }

	[IsReadOnly]
	public int Count() { }

	[IsReadOnly]
	public int CountValuesForKey(TKey key) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	public KeyValueEnumerator<TKey, TValue> GetEnumerator() { }

	[IsReadOnly]
	public NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

	[IsReadOnly]
	public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

	[IsReadOnly]
	public NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

	public Enumerator<TKey, TValue> GetValuesForKey(TKey key) { }

	public void Remove(NativeParallelMultiHashMapIterator<TKey> it) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public void Remove(TKey key, TValueEQ value) { }

	public int Remove(TKey key) { }

	public void set_Capacity(int value) { }

	public bool SetValue(TValue item, NativeParallelMultiHashMapIterator<TKey> it) { }

	private IEnumerator<KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[IsReadOnly]
	public bool TryGetFirstValue(TKey key, out TValue item, out NativeParallelMultiHashMapIterator<TKey> it) { }

	[IsReadOnly]
	public bool TryGetNextValue(out TValue item, ref NativeParallelMultiHashMapIterator<TKey> it) { }

}

