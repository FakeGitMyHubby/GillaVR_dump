namespace Unity.Collections;

internal struct FixedList`2 : T, LinkedSlotVolatile<T>
{
	internal Value data; //Field offset: 0x0

	internal byte* buffer
	{
		 get { } //Length: 68
	}

	internal byte* Buffer
	{
		 get { } //Length: 208
	}

	public int Capacity
	{
		 get { } //Length: 112
		 set { } //Length: 4
	}

	private IEnumerable<Key> Elements
	{
		 get { } //Length: 120
	}

	public bool IsEmpty
	{
		 get { } //Length: 124
	}

	public Key Item
	{
		 get { } //Length: 396
		 set { } //Length: 396
	}

	internal ushort length
	{
		 get { } //Length: 68
		 set { } //Length: 80
	}

	public int Length
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	internal int LengthInBytes
	{
		 get { } //Length: 164
	}

	public void Add(in Key item) { }

	public void AddNoResize(in Key item) { }

	public void AddRange(void* ptr, int length) { }

	public void AddRange(ReadOnlySpan<Key> roSpan) { }

	public void AddRangeNoResize(ReadOnlySpan<Key> roSpan) { }

	public void AddRangeNoResize(void* ptr, int length) { }

	public void AddReplicate(in Key value, int count) { }

	public ReadOnlySpan<Key> AsReadOnlySpan() { }

	public Span<Key> AsSpan() { }

	public void Clear() { }

	public Key ElementAt(int index) { }

	internal byte* get_buffer() { }

	internal byte* get_Buffer() { }

	public int get_Capacity() { }

	private IEnumerable<Key> get_Elements() { }

	public bool get_IsEmpty() { }

	public Key get_Item(int index) { }

	internal ushort get_length() { }

	public int get_Length() { }

	internal int get_LengthInBytes() { }

	public override int GetHashCode() { }

	public Key* GetUnsafePtr() { }

	public Key* GetUnsafeReadOnlyPtr() { }

	public void Insert(int index, in Key item) { }

	public void InsertRange(int index, int count) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

	public static ReadOnlySpan<Key> op_Implicit(in FixedList<Key, Value> container) { }

	public static Span<Key> op_Implicit(in FixedList<Key, Value> container) { }

	public void RemoveAt(int index) { }

	public void RemoveAtSwapBack(int index) { }

	public void RemoveRange(int index, int count) { }

	public void RemoveRangeSwapBack(int index, int count) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, Key value) { }

	internal void set_length(ushort value) { }

	public void set_Length(int value) { }

	public Key[] ToArray() { }

	public NativeArray<Key> ToNativeArray(AllocatorHandle allocator) { }

}

