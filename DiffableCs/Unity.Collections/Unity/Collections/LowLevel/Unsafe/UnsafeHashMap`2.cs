namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerTypeProxy(typeof(UnsafeHashMapDebuggerTypeProxy`2))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
public struct UnsafeHashMap`2 : T, Func<ValueTuple<NavigationDeviceType, EventModifiers>, EventBase>, T, Func<ValueTuple<Renderer, Mesh>, int>
{
	internal struct Enumerator
	{
		[NativeDisableUnsafePtrRestriction]
		internal HashMapHelper<TKey>* m_Data; //Field offset: 0x0
		internal int m_Index; //Field offset: 0x0
		internal int m_BucketIndex; //Field offset: 0x0
		internal int m_NextIndex; //Field offset: 0x0

		internal Enumerator(HashMapHelper<TKey>* data) { }

		internal KVPair<TKey, TValue> GetCurrent() { }

		internal TKey GetCurrentKey() { }

		internal bool MoveNext() { }

		internal void Reset() { }

	}

	public struct Enumerator : Func<ValueTuple<EventModifiers, KeyCode>, EventBase>, T, Func<Task<RegionHandler>, Task>
	{
		internal Enumerator<TKey> m_Enumerator; //Field offset: 0x0

		public KVPair<TKey, TValue> Current
		{
			 get { } //Length: 48
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 136
		}

		public void Dispose() { }

		public KVPair<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal HashMapHelper<TKey> m_Data; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 72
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

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public int get_Count() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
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

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void ThrowAtMaxCapacity() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void ThrowKeyAlreadyAdded(TKey key) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void ThrowKeyNotPresent(TKey key) { }

	public void TrimExcess() { }

	public bool TryAdd(TKey key, TValue item) { }

	public bool TryGetValue(TKey key, out TValue item) { }

}

