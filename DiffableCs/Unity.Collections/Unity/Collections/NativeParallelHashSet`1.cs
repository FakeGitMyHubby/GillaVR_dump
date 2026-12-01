namespace Unity.Collections;

public struct NativeParallelHashSet`1 : List<ValueTuple<Along, int>>, T, List<ValueTuple<Source, Side>>, T
{
	public struct Enumerator : List<ValueTuple<Vector3, float>>, T, List<ValueTuple<Vector3, float>>
	{
		internal UnsafeParallelHashMapDataEnumerator m_Enumerator; //Field offset: 0x0

		public KeyValue<TKey, TValue> Current
		{
			 get { } //Length: 48
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 136
		}

		public void Dispose() { }

		public KeyValue<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct Enumerator : T, List<ValueTuple<Volume, float>>, T
	{
		internal UnsafeParallelHashMapDataEnumerator m_Enumerator; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 104
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 184
		}

		public void Dispose() { }

		public TValue get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct ParallelWriter
	{
		internal ParallelWriter<TKey, bool> m_Data; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 88
		}

		public bool Add(TKey item) { }

		public bool Add(TKey item, int threadIndexOverride) { }

		public int get_Capacity() { }

		public bool TryAdd(TKey item) { }

		public bool TryAdd(TKey item, int threadIndexOverride) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal NativeParallelHashMap<T, bool> m_Data; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 88
		 set { } //Length: 72
	}

	public bool IsCreated
	{
		 get { } //Length: 56
	}

	public bool IsEmpty
	{
		 get { } //Length: 176
	}

	public NativeParallelHashSet`1(int capacity, AllocatorHandle allocator) { }

	public bool Add(T item) { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	public void Clear() { }

	public bool Contains(T item) { }

	public int Count() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public Enumerator<T> GetEnumerator() { }

	public bool Remove(T item) { }

	public void set_Capacity(int value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

	public bool TryAdd(T item) { }

}

