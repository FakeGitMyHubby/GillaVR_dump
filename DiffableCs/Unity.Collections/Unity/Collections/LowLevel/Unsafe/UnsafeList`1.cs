namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
[DebuggerTypeProxy(typeof(UnsafeListTDebugView`1))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
public struct UnsafeList`1 : Func<bool, Transform>, T, Func<Color, T>, T, Func<ConnectFaceRebuildData, IEnumerable<Edge>>, T
{
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public struct ParallelReader
	{
		[NativeDisableUnsafePtrRestriction]
		public readonly T* Ptr; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x0

		internal ParallelReader(T* ptr, int length) { }

		[IsReadOnly]
		public ReadOnlySpan<T> AsReadOnlySpan() { }

		[IsReadOnly]
		public T* GetUnsafeReadOnlyPtr() { }

		public static ReadOnlySpan<T> op_Implicit(in ParallelReader<T> container) { }

	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public struct ParallelWriter
	{
		[NativeDisableUnsafePtrRestriction]
		public UnsafeList<T>* ListData; //Field offset: 0x0

		public void* Ptr
		{
			[IsReadOnly]
			 get { } //Length: 24
		}

		internal ParallelWriter(UnsafeList<T>* listData) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void AddNoResize(T value) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void AddRangeNoResize(void* ptr, int count) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void AddRangeNoResize(ReadOnlySpan<T> roSpan) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void AddRangeNoResize(UnsafeList<T> list) { }

		[IsReadOnly]
		public void* get_Ptr() { }

	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public struct ReadOnly : Func<Task[], TResult>, T
	{
		internal HashMapHelper<T> m_Data; //Field offset: 0x0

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
			 get { } //Length: 120
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 120
		}

		internal ReadOnly(ref HashMapHelper<T> data) { }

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

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public struct ReadOnly : T, Func<bool, GameObject>
	{
		[NativeDisableUnsafePtrRestriction]
		public readonly T* Ptr; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x0

		public bool IsCreated
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 68
		}

		internal ReadOnly(T* ptr, int length) { }

		[IsReadOnly]
		public ReadOnlySpan<T> AsReadOnlySpan() { }

		[IsReadOnly]
		public bool get_IsCreated() { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		public Enumerator<T> GetEnumerator() { }

		[IsReadOnly]
		public T* GetUnsafeReadOnlyPtr() { }

		public static ReadOnlySpan<T> op_Implicit(in ReadOnly<T> container) { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	public T* Ptr; //Field offset: 0x0
	public int m_length; //Field offset: 0x0
	public int m_capacity; //Field offset: 0x0
	public AllocatorHandle Allocator; //Field offset: 0x0
	private readonly int padding; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 68
	}

	public T Item
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public UnsafeList`1(int initialCapacity, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	public UnsafeList`1(T* ptr, int length) { }

	public void Add(in T value) { }

	public void AddNoResize(T value) { }

	public void AddRange(void* ptr, int count) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public void AddRange(UnsafeList<T> container) { }

	public void AddRange(ReadOnlySpan<T> roSpan) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public void AddRangeNoResize(UnsafeList<T> list) { }

	public void AddRangeNoResize(ReadOnlySpan<T> roSpan) { }

	public void AddRangeNoResize(void* ptr, int count) { }

	public void AddReplicate(in T value, int count) { }

	public ParallelReader<T> AsParallelReader() { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	[IsReadOnly]
	public ReadOnlySpan<T> AsReadOnlySpan() { }

	[WriteAccessRequired]
	public Span<T> AsSpan() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckBeginEnd(int begin, int end) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckBeginEndNoLength(int begin, int end) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckIndexCount(int index, int count) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckNoResizeHasEnoughCapacity(int length, int index) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckNoResizeHasEnoughCapacity(int length) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckNull(void* listData) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckResize(int currentLength, int numElements, int maxCapacity) { }

	public void Clear() { }

	public void CopyFrom(in ReadOnlySpan<T> other) { }

	public static UnsafeList<T>* Create(int initialCapacity, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	internal static UnsafeList<T>* Create(int initialCapacity, ref U allocator, NativeArrayOptions options) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	internal static void Destroy(UnsafeList<T>* listData, ref U allocator) { }

	public static void Destroy(UnsafeList<T>* listData) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	internal void Dispose(ref U allocator) { }

	public void Dispose() { }

	public T ElementAt(int index) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	public Enumerator<T> GetEnumerator() { }

	[WriteAccessRequired]
	public T* GetUnsafePtr() { }

	[IsReadOnly]
	public T* GetUnsafeReadOnlyPtr() { }

	public void InsertRange(int index, int count) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

	[WriteAccessRequired]
	public static Span<T> op_Implicit(in UnsafeList<T> container) { }

	public static ReadOnlySpan<T> op_Implicit(in UnsafeList<T> container) { }

	public void RemoveAt(int index) { }

	public void RemoveAtSwapBack(int index) { }

	public void RemoveRange(int index, int count) { }

	public void RemoveRangeSwapBack(int index, int count) { }

	public void Resize(int length, NativeArrayOptions options = null) { }

	private void ResizeExact(int capacity) { }

	private void ResizeExact(ref U allocator, int newCapacity) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, T value) { }

	public void set_Length(int value) { }

	private void SetCapacity(ref U allocator, int capacity) { }

	public void SetCapacity(int capacity) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void TrimExcess() { }

}

