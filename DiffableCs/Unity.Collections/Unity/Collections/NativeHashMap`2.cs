namespace Unity.Collections;

public struct NativeHashMap`2 : T, List<ValueTuple<int, List<int>>>, T, List<ValueTuple<int, int>>
{
	public struct Enumerator : List<ValueTuple<GoreSection, Vector3>>, T, List<ValueTuple<int, List<int>>>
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

	public struct ReadOnly
	{
		internal ReadOnly m_BitArray; //Field offset: 0x0

		public bool IsCreated
		{
			 get { } //Length: 16
		}

		public bool IsEmpty
		{
			 get { } //Length: 32
		}

		public int Length
		{
			 get { } //Length: 8
		}

		internal ReadOnly(ref NativeBitArray data) { }

		private void CheckRead() { }

		public int CountBits(int pos, int numBits = null) { }

		public int Find(int pos, int numBits) { }

		public int Find(int pos, int count, int numBits) { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public int get_Length() { }

		public ulong GetBits(int pos, int numBits = null) { }

		public bool IsSet(int pos) { }

		public bool TestAll(int pos, int numBits = null) { }

		public bool TestAny(int pos, int numBits = null) { }

		public bool TestNone(int pos, int numBits = null) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal HashMapHelper<TKey>* m_Data; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 24
		 set { } //Length: 68
	}

	public int Count
	{
		 get { } //Length: 24
	}

	public bool IsCreated
	{
		 get { } //Length: 60
	}

	public bool IsEmpty
	{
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

	private void CheckRead() { }

	private void CheckWrite() { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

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

