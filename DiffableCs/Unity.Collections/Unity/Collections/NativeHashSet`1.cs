namespace Unity.Collections;

[DebuggerTypeProxy(typeof(NativeHashSetDebuggerTypeProxy`1))]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[NativeContainer]
public struct NativeHashSet`1 : T, Func<TSource, bool>, T, Func<TSource, TElement>
{
	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct Enumerator : Func<TSource, bool>, T, Func<TSource, IEnumerable<TResult>>
	{
		[NativeDisableUnsafePtrRestriction]
		internal Enumerator<T> m_Enumerator; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 80
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[DefaultMember("Item")]
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct ReadOnly : Func<TSource, bool>, T
	{
		[NativeDisableUnsafePtrRestriction]
		internal HashMapHelper<TKey>* m_Data; //Field offset: 0x0

		public int Capacity
		{
			[IsReadOnly]
			 get { } //Length: 24
		}

		public int Count
		{
			[IsReadOnly]
			 get { } //Length: 24
		}

		public bool IsCreated
		{
			[IsReadOnly]
			 get { } //Length: 60
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 180
		}

		public TValue Item
		{
			[IsReadOnly]
			 get { } //Length: 84
		}

		internal ReadOnly(ref NativeHashMap<TKey, TValue> data) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[IsReadOnly]
		private void CheckRead() { }

		[IsReadOnly]
		public bool ContainsKey(TKey key) { }

		[IsReadOnly]
		public int get_Capacity() { }

		[IsReadOnly]
		public int get_Count() { }

		[IsReadOnly]
		public bool get_IsCreated() { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		[IsReadOnly]
		public TValue get_Item(TKey key) { }

		[IsReadOnly]
		public Enumerator<TKey, TValue> GetEnumerator() { }

		[IsReadOnly]
		public NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

		[IsReadOnly]
		public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

		[IsReadOnly]
		public NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

		private IEnumerator<KVPair<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.KVPair<TKey,TValue>>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		[IsReadOnly]
		private void ThrowKeyNotPresent(TKey key) { }

		[IsReadOnly]
		public bool TryGetValue(TKey key, out TValue item) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal HashMapHelper<T>* m_Data; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 24
		 set { } //Length: 68
	}

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 60
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 180
	}

	public NativeHashSet`1(int initialCapacity, AllocatorHandle allocator) { }

	public bool Add(T item) { }

	public ReadOnly<T> AsReadOnly() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[IsReadOnly]
	private void CheckRead() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckWrite() { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public int get_Count() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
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

