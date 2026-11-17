namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerTypeProxy(typeof(UnsafeHashSetDebuggerTypeProxy`1))]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
public struct UnsafeHashSet`1 : Func<Task[], TResult>, T, Func<Vector3[], int>, T
{
	public struct Enumerator : T, Func<object[], object>, T
	{
		internal Enumerator<T> m_Enumerator; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 104
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 296
		}

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[DefaultMember("Item")]
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
	public struct ReadOnly : T, Func<ValueTuple<EventModifiers, char>, EventBase>
	{
		[NativeDisableUnsafePtrRestriction]
		internal HashMapHelper<TKey> m_Data; //Field offset: 0x0

		public int Capacity
		{
			[IsReadOnly]
			 get { } //Length: 8
		}

		public int Count
		{
			[IsReadOnly]
			 get { } //Length: 8
		}

		public bool IsCreated
		{
			[IsReadOnly]
			 get { } //Length: 52
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 100
		}

		public TValue Item
		{
			[IsReadOnly]
			 get { } //Length: 92
		}

		internal ReadOnly(ref HashMapHelper<TKey> data) { }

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

		[IsReadOnly]
		public bool TryGetValue(TKey key, out TValue item) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal HashMapHelper<T> m_Data; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 8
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

	public UnsafeHashSet`1(int initialCapacity, AllocatorHandle allocator) { }

	public bool Add(T item) { }

	public ReadOnly<T> AsReadOnly() { }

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

