namespace Unity.Collections;

[DebuggerTypeProxy(typeof(FixedList64BytesDebugView`1))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
public struct FixedList64Bytes`1 : ForJobStruct<CpuCopyJob<Vertex>>, T, ForJobStruct<RadixSortBatchPrefixSumJob<int>>, T, ForJobStruct<RadixSortBatchPrefixSumJob<ulong>>, T, ForJobStruct<RadixSortBucketCountJob<int>>, T, ForJobStruct<RadixSortBucketCountJob<ulong>>, T, ForJobStruct<TileRangeExpansionJob>, T, FrameOut<T>, T
{
	public struct Enumerator : FixedList64Bytes<T>, T, FixedList64Bytes<T>
	{
		private FixedList32Bytes<T> m_List; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 160
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 248
		}

		public Enumerator(ref FixedList32Bytes<T> list) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[SerializeField]
	internal FixedBytes64Align8 data; //Field offset: 0x0

	internal byte* buffer
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	internal byte* Buffer
	{
		[IsReadOnly]
		 get { } //Length: 80
	}

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 80
		 set { } //Length: 4
	}

	[CreateProperty]
	private IEnumerable<T> Elements
	{
		 get { } //Length: 56
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 84
	}

	public T Item
	{
		[IsReadOnly]
		 get { } //Length: 144
		 set { } //Length: 148
	}

	internal ushort length
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[CreateProperty]
	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 44
		 set { } //Length: 56
	}

	internal int LengthInBytes
	{
		 get { } //Length: 76
	}

	public FixedList64Bytes`1(in FixedList4096Bytes<T> other) { }

	public FixedList64Bytes`1(in FixedList128Bytes<T> other) { }

	public FixedList64Bytes`1(in FixedList32Bytes<T> other) { }

	public FixedList64Bytes`1(in FixedList512Bytes<T> other) { }

	public void Add(in T item) { }

	public void AddNoResize(in T item) { }

	public void AddRange(ReadOnlySpan<T> roSpan) { }

	public void AddRange(void* ptr, int length) { }

	public void AddRangeNoResize(void* ptr, int length) { }

	public void AddRangeNoResize(ReadOnlySpan<T> roSpan) { }

	public void AddReplicate(in T value, int count) { }

	[IsReadOnly]
	public ReadOnlySpan<T> AsReadOnlySpan() { }

	[WriteAccessRequired]
	public Span<T> AsSpan() { }

	public void Clear() { }

	public int CompareTo(FixedList4096Bytes<T> other) { }

	public int CompareTo(FixedList32Bytes<T> other) { }

	public int CompareTo(FixedList128Bytes<T> other) { }

	public int CompareTo(FixedList64Bytes<T> other) { }

	public int CompareTo(FixedList512Bytes<T> other) { }

	public T ElementAt(int index) { }

	[ExcludeFromBurstCompatTesting("Takes managed object")]
	public override bool Equals(object obj) { }

	public bool Equals(FixedList32Bytes<T> other) { }

	public bool Equals(FixedList64Bytes<T> other) { }

	public bool Equals(FixedList512Bytes<T> other) { }

	public bool Equals(FixedList128Bytes<T> other) { }

	public bool Equals(FixedList4096Bytes<T> other) { }

	[IsReadOnly]
	internal byte* get_buffer() { }

	[IsReadOnly]
	internal byte* get_Buffer() { }

	[IsReadOnly]
	public int get_Capacity() { }

	private IEnumerable<T> get_Elements() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	[IsReadOnly]
	public T get_Item(int index) { }

	[IsReadOnly]
	internal ushort get_length() { }

	[IsReadOnly]
	public int get_Length() { }

	internal int get_LengthInBytes() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	[WriteAccessRequired]
	public T* GetUnsafePtr() { }

	[IsReadOnly]
	public T* GetUnsafeReadOnlyPtr() { }

	internal int Initialize(in FixedList128Bytes<T> other) { }

	internal int Initialize(in FixedList32Bytes<T> other) { }

	internal int Initialize(in FixedList512Bytes<T> other) { }

	internal int Initialize(in FixedList4096Bytes<T> other) { }

	public void Insert(int index, in T item) { }

	public void InsertRange(int index, int count) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

	public static bool op_Equality(in FixedList64Bytes<T> a, in FixedList64Bytes<T> b) { }

	public static bool op_Equality(in FixedList64Bytes<T> a, in FixedList4096Bytes<T> b) { }

	public static bool op_Equality(in FixedList64Bytes<T> a, in FixedList128Bytes<T> b) { }

	public static bool op_Equality(in FixedList64Bytes<T> a, in FixedList512Bytes<T> b) { }

	public static bool op_Equality(in FixedList64Bytes<T> a, in FixedList32Bytes<T> b) { }

	public static FixedList64Bytes<T> op_Implicit(in FixedList128Bytes<T> other) { }

	public static FixedList64Bytes<T> op_Implicit(in FixedList512Bytes<T> other) { }

	public static FixedList64Bytes<T> op_Implicit(in FixedList4096Bytes<T> other) { }

	public static FixedList64Bytes<T> op_Implicit(in FixedList32Bytes<T> other) { }

	public static ReadOnlySpan<T> op_Implicit(in FixedList64Bytes<T> container) { }

	[WriteAccessRequired]
	public static Span<T> op_Implicit(in FixedList64Bytes<T> container) { }

	public static bool op_Inequality(in FixedList64Bytes<T> a, in FixedList64Bytes<T> b) { }

	public static bool op_Inequality(in FixedList64Bytes<T> a, in FixedList32Bytes<T> b) { }

	public static bool op_Inequality(in FixedList64Bytes<T> a, in FixedList512Bytes<T> b) { }

	public static bool op_Inequality(in FixedList64Bytes<T> a, in FixedList4096Bytes<T> b) { }

	public static bool op_Inequality(in FixedList64Bytes<T> a, in FixedList128Bytes<T> b) { }

	public void RemoveAt(int index) { }

	public void RemoveAtSwapBack(int index) { }

	public void RemoveRange(int index, int count) { }

	public void RemoveRangeSwapBack(int index, int count) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, T value) { }

	internal void set_length(ushort value) { }

	public void set_Length(int value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[ExcludeFromBurstCompatTesting("Returns managed array")]
	public T[] ToArray() { }

	public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

}

