namespace Unity.Collections;

[DebuggerTypeProxy(typeof(NativeParallelMultiHashMapDebuggerTypeProxy`2))]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
[NativeContainer]
public struct NativeParallelMultiHashMap`2 : T, Func<TSource, TResult>, T, Func<TSource, bool>
{
	public struct Enumerator : T, Func<TSource, bool>, T
	{
		internal NativeParallelMultiHashMap<TKey, TValue> hashmap; //Field offset: 0x0
		internal TKey key; //Field offset: 0x0
		internal byte isFirst; //Field offset: 0x0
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

	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct KeyValueEnumerator : Func<TSource, TResult>, T, Func<TSource, bool>
	{
		internal UnsafeParallelHashMapDataEnumerator m_Enumerator; //Field offset: 0x0

		public KeyValue<TKey, TValue> Current
		{
			[IsReadOnly]
			 get { } //Length: 128
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		public void Dispose() { }

		[IsReadOnly]
		public KeyValue<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
	[NativeContainer]
	[NativeContainerIsAtomicWriteOnly]
	public struct ParallelWriter
	{
		internal ParallelWriter<TKey, TValue> m_Writer; //Field offset: 0x0

		public int Capacity
		{
			[IsReadOnly]
			 get { } //Length: 120
		}

		public int m_ThreadIndex
		{
			 get { } //Length: 8
		}

		public void Add(TKey key, TValue item) { }

		public void Add(TKey key, TValue item, int threadIndexOverride) { }

		[IsReadOnly]
		public int get_Capacity() { }

		public int get_m_ThreadIndex() { }

	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct ReadOnly : T, Func<TSource, IEnumerable<TResult>>
	{
		internal UnsafeParallelHashMap<T, bool> m_Data; //Field offset: 0x0

		public int Capacity
		{
			[IsReadOnly]
			 get { } //Length: 56
		}

		public bool IsCreated
		{
			[IsReadOnly]
			 get { } //Length: 52
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 168
		}

		internal ReadOnly(ref NativeParallelHashSet<T> data) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[IsReadOnly]
		private void CheckRead() { }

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
	internal UnsafeParallelMultiHashMap<TKey, TValue> m_MultiHashMapData; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 120
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 120
	}

	public NativeParallelMultiHashMap`2(int capacity, AllocatorHandle allocator) { }

	public void Add(TKey key, TValue item) { }

	public ParallelWriter<TKey, TValue> AsParallelWriter() { }

	public ReadOnly<TKey, TValue> AsReadOnly() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[IsReadOnly]
	private void CheckRead() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckWrite() { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	[IsReadOnly]
	public int Count() { }

	public int CountValuesForKey(TKey key) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	public KeyValueEnumerator<TKey, TValue> GetEnumerator() { }

	public NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

	public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

	public NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

	public Enumerator<TKey, TValue> GetValuesForKey(TKey key) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	internal void Initialize(int capacity, ref U allocator) { }

	public void Remove(NativeParallelMultiHashMapIterator<TKey> it) { }

	public int Remove(TKey key) { }

	public void set_Capacity(int value) { }

	public bool SetValue(TValue item, NativeParallelMultiHashMapIterator<TKey> it) { }

	private IEnumerator<KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetFirstValue(TKey key, out TValue item, out NativeParallelMultiHashMapIterator<TKey> it) { }

	public bool TryGetNextValue(out TValue item, ref NativeParallelMultiHashMapIterator<TKey> it) { }

}

