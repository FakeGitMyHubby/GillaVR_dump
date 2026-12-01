namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeList`1 : T, List<Entry>, T, List<EntryProcessor>, T, List<EventCallbackFunctorBase>
{
	public struct ParallelReader
	{
		public readonly U* Ptr; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x0

		internal ParallelReader(U* ptr, int length) { }

		public ReadOnlySpan<U> AsReadOnlySpan() { }

		public U* GetUnsafeReadOnlyPtr() { }

		public static ReadOnlySpan<U> op_Implicit(in ParallelReader<U> container) { }

	}

	public struct ParallelWriter
	{
		public UnsafeList<T>* ListData; //Field offset: 0x0

		public void* Ptr
		{
			 get { } //Length: 24
		}

		internal ParallelWriter(UnsafeList<T>* listData) { }

		public void AddNoResize(T value) { }

		public void AddRangeNoResize(void* ptr, int count) { }

		public void AddRangeNoResize(ReadOnlySpan<T> roSpan) { }

		public void AddRangeNoResize(UnsafeList<T> list) { }

		public void* get_Ptr() { }

	}

	public struct ReadOnly : T, List<EntityKey>
	{
		internal HashMapHelper<TValue> m_Data; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 8
		}

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsCreated
		{
			 get { } //Length: 120
		}

		public bool IsEmpty
		{
			 get { } //Length: 120
		}

		internal ReadOnly(ref HashMapHelper<TValue> data) { }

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

	public struct ReadOnly : List<EntityMemberRole>, T
	{
		public readonly U* Ptr; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x0

		public bool IsCreated
		{
			 get { } //Length: 16
		}

		public bool IsEmpty
		{
			 get { } //Length: 68
		}

		internal ReadOnly(U* ptr, int length) { }

		public ReadOnlySpan<U> AsReadOnlySpan() { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public Enumerator<U> GetEnumerator() { }

		public U* GetUnsafeReadOnlyPtr() { }

		public static ReadOnlySpan<U> op_Implicit(in ReadOnly<U> container) { }

		private IEnumerator<U> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	public T* Ptr; //Field offset: 0x0
	public int m_length; //Field offset: 0x0
	public int m_capacity; //Field offset: 0x0
	public AllocatorHandle Allocator; //Field offset: 0x0
	private readonly int padding; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		 get { } //Length: 68
	}

	public T Item
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public int Length
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public UnsafeList`1(int initialCapacity, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	public UnsafeList`1(T* ptr, int length) { }

	public void Add(in T value) { }

	public void AddNoResize(T value) { }

	public void AddRange(void* ptr, int count) { }

	public void AddRange(UnsafeList<T> container) { }

	public void AddRange(ReadOnlySpan<T> roSpan) { }

	public void AddRangeNoResize(UnsafeList<T> list) { }

	public void AddRangeNoResize(ReadOnlySpan<T> roSpan) { }

	public void AddRangeNoResize(void* ptr, int count) { }

	public void AddReplicate(in T value, int count) { }

	public ParallelReader<T> AsParallelReader() { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	public ReadOnlySpan<T> AsReadOnlySpan() { }

	public Span<T> AsSpan() { }

	private void CheckBeginEnd(int begin, int end) { }

	private void CheckBeginEndNoLength(int begin, int end) { }

	private void CheckIndexCount(int index, int count) { }

	private void CheckNoResizeHasEnoughCapacity(int length, int index) { }

	private void CheckNoResizeHasEnoughCapacity(int length) { }

	internal static void CheckNull(void* listData) { }

	private static void CheckResize(int currentLength, int numElements, int maxCapacity) { }

	public void Clear() { }

	public void CopyFrom(in ReadOnlySpan<T> other) { }

	public static UnsafeList<T>* Create(int initialCapacity, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	internal static UnsafeList<T>* Create(int initialCapacity, ref T allocator, NativeArrayOptions options) { }

	internal static void Destroy(UnsafeList<T>* listData, ref T allocator) { }

	public static void Destroy(UnsafeList<T>* listData) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	internal void Dispose(ref U allocator) { }

	public void Dispose() { }

	public T ElementAt(int index) { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public Enumerator<T> GetEnumerator() { }

	public T* GetUnsafePtr() { }

	public T* GetUnsafeReadOnlyPtr() { }

	public void InsertRange(int index, int count) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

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

