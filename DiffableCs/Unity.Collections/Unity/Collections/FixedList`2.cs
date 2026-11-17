namespace Unity.Collections;

[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(FixedBytes32Align8)})]
internal struct FixedList`2 : FixedList512Bytes<T>, T
{
	[SerializeField]
	internal U data; //Field offset: 0x0

	internal byte* buffer
	{
		[IsReadOnly]
		 get { } //Length: 68
	}

	internal byte* Buffer
	{
		[IsReadOnly]
		 get { } //Length: 208
	}

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 112
		 set { } //Length: 4
	}

	[CreateProperty]
	private IEnumerable<T> Elements
	{
		 get { } //Length: 120
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 124
	}

	public T Item
	{
		[IsReadOnly]
		 get { } //Length: 396
		 set { } //Length: 396
	}

	internal ushort length
	{
		[IsReadOnly]
		 get { } //Length: 68
		 set { } //Length: 80
	}

	[CreateProperty]
	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 120
		 set { } //Length: 136
	}

	internal int LengthInBytes
	{
		[IsReadOnly]
		 get { } //Length: 164
	}

	public void Add(in T item) { }

	public void AddNoResize(in T item) { }

	public void AddRange(void* ptr, int length) { }

	public void AddRange(ReadOnlySpan<T> roSpan) { }

	public void AddRangeNoResize(ReadOnlySpan<T> roSpan) { }

	public void AddRangeNoResize(void* ptr, int length) { }

	public void AddReplicate(in T value, int count) { }

	[IsReadOnly]
	public ReadOnlySpan<T> AsReadOnlySpan() { }

	[WriteAccessRequired]
	public Span<T> AsSpan() { }

	public void Clear() { }

	public T ElementAt(int index) { }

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

	[IsReadOnly]
	internal int get_LengthInBytes() { }

	public override int GetHashCode() { }

	[WriteAccessRequired]
	public T* GetUnsafePtr() { }

	[IsReadOnly]
	public T* GetUnsafeReadOnlyPtr() { }

	public void Insert(int index, in T item) { }

	public void InsertRange(int index, int count) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

	public static ReadOnlySpan<T> op_Implicit(in FixedList<T, U> container) { }

	[WriteAccessRequired]
	public static Span<T> op_Implicit(in FixedList<T, U> container) { }

	public void RemoveAt(int index) { }

	public void RemoveAtSwapBack(int index) { }

	public void RemoveRange(int index, int count) { }

	public void RemoveRangeSwapBack(int index, int count) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, T value) { }

	internal void set_length(ushort value) { }

	public void set_Length(int value) { }

	[ExcludeFromBurstCompatTesting("Returns managed array")]
	public T[] ToArray() { }

	public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

}

