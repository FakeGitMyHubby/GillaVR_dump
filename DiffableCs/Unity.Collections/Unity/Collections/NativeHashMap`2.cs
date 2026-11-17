namespace Unity.Collections;

[DebuggerTypeProxy(typeof(NativeHashMapDebuggerTypeProxy`2))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
[NativeContainer]
public struct NativeHashMap`2 : Func<TSource, bool>, T, Func<TSource, TKey>, T
{
	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct Enumerator : T, Func<TSource, bool>, T
	{
		[NativeDisableUnsafePtrRestriction]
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

	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct ReadOnly
	{
		[NativeDisableUnsafePtrRestriction]
		internal ReadOnly m_BitArray; //Field offset: 0x0

		public bool IsCreated
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 32
		}

		public int Length
		{
			[IsReadOnly]
			 get { } //Length: 8
		}

		internal ReadOnly(ref NativeBitArray data) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[IsReadOnly]
		private void CheckRead() { }

		[IsReadOnly]
		public int CountBits(int pos, int numBits = null) { }

		[IsReadOnly]
		public int Find(int pos, int numBits) { }

		[IsReadOnly]
		public int Find(int pos, int count, int numBits) { }

		[IsReadOnly]
		public bool get_IsCreated() { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		[IsReadOnly]
		public int get_Length() { }

		[IsReadOnly]
		public ulong GetBits(int pos, int numBits = null) { }

		[IsReadOnly]
		public bool IsSet(int pos) { }

		[IsReadOnly]
		public bool TestAll(int pos, int numBits = null) { }

		[IsReadOnly]
		public bool TestAny(int pos, int numBits = null) { }

		[IsReadOnly]
		public bool TestNone(int pos, int numBits = null) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal HashMapHelper<TKey>* m_Data; //Field offset: 0x0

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

	public TValue Item
	{
		 get { } //Length: 84
		 set { } //Length: 196
	}

	public NativeHashMap`2(int initialCapacity, AllocatorHandle allocator) { }

	public void Add(TKey key, TValue item) { }

	public ReadOnly<TKey, TValue> AsReadOnly() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[IsReadOnly]
	private void CheckRead() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckWrite() { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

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

