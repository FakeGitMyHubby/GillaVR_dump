namespace Unity.Collections;

[DebuggerDisplay("Length = {m_ListData == null ? default : m_ListData->Length}, Capacity = {m_ListData == null ? default : m_ListData->Capacity}")]
[DebuggerTypeProxy(typeof(NativeListDebugView`1))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[NativeContainer]
public struct NativeList`1 : Func<T, T>, T, Func<T, bool>, T, Func<T, string>, T
{
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct ReadOnly : T, Func<TSource, TKey>
	{
		[NativeDisableUnsafePtrRestriction]
		internal HashMapHelper<T>* m_Data; //Field offset: 0x0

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

		internal ReadOnly(ref NativeHashSet<T> data) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[IsReadOnly]
		private void CheckRead() { }

		[IsReadOnly]
		public bool Contains(T item) { }

		[IsReadOnly]
		public int get_Capacity() { }

		[IsReadOnly]
		public int get_Count() { }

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
	[NativeDisableUnsafePtrRestriction]
	internal UnsafeList<T>* m_ListData; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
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
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 60
	}

	public T Item
	{
		 get { } //Length: 64
		 set { } //Length: 80
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 44
		 set { } //Length: 72
	}

	public NativeList`1(AllocatorHandle allocator) { }

	public NativeList`1(int initialCapacity, AllocatorHandle allocator) { }

	public void Add(in T value) { }

	public void AddNoResize(T value) { }

	public void AddRange(NativeArray<T> array) { }

	public void AddRange(ReadOnlySpan<T> roSpan) { }

	public void AddRange(NativeList<T> list) { }

	public void AddRange(void* ptr, int count) { }

	public void AddRangeNoResize(ReadOnlySpan<T> roSpan) { }

	public void AddRangeNoResize(NativeList<T> list) { }

	public void AddRangeNoResize(void* ptr, int count) { }

	public void AddReplicate(in T value, int count) { }

	public NativeArray<T> AsArray() { }

	public NativeArray<T> AsDeferredJobArray() { }

	public ReadOnly<T> AsParallelReader() { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	[IsReadOnly]
	public ReadOnlySpan<T> AsReadOnlySpan() { }

	[WriteAccessRequired]
	public Span<T> AsSpan() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckArgPositive(int value) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckHandleMatches(AllocatorHandle handle) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckIndexInRange(int value, int length) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckInitialCapacity(int initialCapacity) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckSufficientCapacity(int capacity, int length) { }

	public void Clear() { }

	public void CopyFrom(in ReadOnlySpan<T> other) { }

	public void Dispose() { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	internal void Dispose(ref U allocator) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public T ElementAt(int index) { }

	[IsReadOnly]
	public int get_Capacity() { }

	public int get_Count() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	public Enumerator<T> GetEnumerator() { }

	public UnsafeList<T>* GetUnsafeList() { }

	[WriteAccessRequired]
	public T* GetUnsafePtr() { }

	[IsReadOnly]
	public T* GetUnsafeReadOnlyPtr() { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	internal void Initialize(int initialCapacity, ref U allocator) { }

	public void InsertRange(int index, int count) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	internal static NativeList<T> New(int initialCapacity, ref U allocator) { }

	[WriteAccessRequired]
	public static Span<T> op_Implicit(in NativeList<T> container) { }

	[Obsolete("Implicit cast from `NativeList<T>` to `NativeArray<T>` has been deprecated; Use '.AsArray()' method to do explicit cast instead.", False)]
	public static NativeArray<T> op_Implicit(NativeList<T> nativeList) { }

	public static ReadOnlySpan<T> op_Implicit(in NativeList<T> container) { }

	public void RemoveAt(int index) { }

	public void RemoveAtSwapBack(int index) { }

	public void RemoveRange(int index, int count) { }

	public void RemoveRangeSwapBack(int index, int count) { }

	public void Resize(int length, NativeArrayOptions options) { }

	public void ResizeUninitialized(int length) { }

	public void set_Capacity(int value) { }

	public void set_Count(int value) { }

	public void set_Item(int index, T value) { }

	public void set_Length(int value) { }

	public void SetCapacity(int capacity) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public NativeArray<T> ToArray(AllocatorHandle allocator) { }

	public void TrimExcess() { }

}

