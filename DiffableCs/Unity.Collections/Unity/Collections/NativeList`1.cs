namespace Unity.Collections;

public struct NativeList`1 : T, List<ValueTuple<string, ulong>>, T, List<ValueTuple<Transform, Vector3>>, T, List<ValueTuple<Transform, Vector3>>
{
	public struct ReadOnly : List<ValueTuple<object, ValueTuple<Type, int>>>, T
	{
		internal HashMapHelper<TValue>* m_Data; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 24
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

		internal ReadOnly(ref NativeHashSet<TValue> data) { }

		private void CheckRead() { }

		public bool Contains(TValue item) { }

		public int get_Capacity() { }

		public int get_Count() { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public Enumerator<TValue> GetEnumerator() { }

		private IEnumerator<TValue> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public NativeArray<TValue> ToNativeArray(AllocatorHandle allocator) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal UnsafeList<U>* m_ListData; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 44
		 set { } //Length: 68
	}

	public int Count
	{
		 get { } //Length: 80
		 set { } //Length: 108
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		 get { } //Length: 60
	}

	public U Item
	{
		 get { } //Length: 64
		 set { } //Length: 80
	}

	public int Length
	{
		 get { } //Length: 44
		 set { } //Length: 72
	}

	public NativeList`1(AllocatorHandle allocator) { }

	public NativeList`1(int initialCapacity, AllocatorHandle allocator) { }

	public void Add(in U value) { }

	public void AddNoResize(U value) { }

	public void AddRange(NativeArray<U> array) { }

	public void AddRange(ReadOnlySpan<U> roSpan) { }

	public void AddRange(NativeList<U> list) { }

	public void AddRange(void* ptr, int count) { }

	public void AddRangeNoResize(ReadOnlySpan<U> roSpan) { }

	public void AddRangeNoResize(NativeList<U> list) { }

	public void AddRangeNoResize(void* ptr, int count) { }

	public void AddReplicate(in U value, int count) { }

	public NativeArray<U> AsArray() { }

	public NativeArray<U> AsDeferredJobArray() { }

	public ReadOnly<U> AsParallelReader() { }

	public ParallelWriter<U> AsParallelWriter() { }

	public ReadOnly<U> AsReadOnly() { }

	public ReadOnlySpan<U> AsReadOnlySpan() { }

	public Span<U> AsSpan() { }

	private static void CheckArgPositive(int value) { }

	private void CheckHandleMatches(AllocatorHandle handle) { }

	private static void CheckIndexInRange(int value, int length) { }

	private static void CheckInitialCapacity(int initialCapacity) { }

	private static void CheckSufficientCapacity(int capacity, int length) { }

	public void Clear() { }

	public void CopyFrom(in ReadOnlySpan<U> other) { }

	public void Dispose() { }

	internal void Dispose(ref U allocator) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public U ElementAt(int index) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public U get_Item(int index) { }

	public int get_Length() { }

	public Enumerator<U> GetEnumerator() { }

	public UnsafeList<U>* GetUnsafeList() { }

	public U* GetUnsafePtr() { }

	public U* GetUnsafeReadOnlyPtr() { }

	internal void Initialize(int initialCapacity, ref T allocator) { }

	public void InsertRange(int index, int count) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

	internal static NativeList<U> New(int initialCapacity, ref T allocator) { }

	public static Span<U> op_Implicit(in NativeList<U> container) { }

	public static NativeArray<U> op_Implicit(NativeList<U> nativeList) { }

	public static ReadOnlySpan<U> op_Implicit(in NativeList<U> container) { }

	public void RemoveAt(int index) { }

	public void RemoveAtSwapBack(int index) { }

	public void RemoveRange(int index, int count) { }

	public void RemoveRangeSwapBack(int index, int count) { }

	public void Resize(int length, NativeArrayOptions options) { }

	public void ResizeUninitialized(int length) { }

	public void set_Capacity(int value) { }

	public void set_Count(int value) { }

	public void set_Item(int index, U value) { }

	public void set_Length(int value) { }

	public void SetCapacity(int capacity) { }

	private IEnumerator<U> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public NativeArray<U> ToArray(AllocatorHandle allocator) { }

	public void TrimExcess() { }

}

