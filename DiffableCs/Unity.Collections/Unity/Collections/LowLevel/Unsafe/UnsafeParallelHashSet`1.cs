namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerTypeProxy(typeof(UnsafeParallelHashSetDebuggerTypeProxy`1))]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
public struct UnsafeParallelHashSet`1 : Func<DownloadDataCompletedEventArgs, byte[]>, T, Func<DownloadStringCompletedEventArgs, string>, T
{
	public struct Enumerator : T, Func<ConnectFaceRebuildData, FaceRebuildData>, T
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

	public struct Enumerator : T, Func<DataTable, IEnumerable<Type>>, T
	{
		internal UnsafeParallelHashMapDataEnumerator m_Enumerator; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 280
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

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	[NativeContainerIsAtomicWriteOnly]
	public struct ParallelWriter
	{
		internal ParallelWriter<T, bool> m_Data; //Field offset: 0x0

		public int Capacity
		{
			[IsReadOnly]
			 get { } //Length: 120
		}

		public bool Add(T item) { }

		public bool Add(T item, int threadIndexOverride) { }

		[IsReadOnly]
		public int get_Capacity() { }

		public bool TryAdd(T item) { }

		public bool TryAdd(T item, int threadIndexOverride) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal UnsafeParallelHashMap<T, bool> m_Data; //Field offset: 0x0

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

	public UnsafeParallelHashSet`1(int capacity, AllocatorHandle allocator) { }

	public bool Add(T item) { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	public void Clear() { }

	public bool Contains(T item) { }

	public int Count() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

	[IsReadOnly]
	public int get_Capacity() { }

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

	public bool TryAdd(T item) { }

}

