namespace Unity.Collections;

public struct FixedList128Bytes`1 : List<T>, T, List<T>, T, List<Type>, T, List<T>, T, List<T>, T, List<TSource>, T, List<B>, T
{
	public struct Enumerator : ListChangedEventArgs<Volume>, T, ListChangedEventHandler<T>
	{
		private FixedList64Bytes<U> m_List; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public U Current
		{
			 get { } //Length: 160
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 248
		}

		public Enumerator(ref FixedList64Bytes<U> list) { }

		public void Dispose() { }

		public U get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal FixedBytes128Align8 data; //Field offset: 0x0

	internal byte* buffer
	{
		 get { } //Length: 8
	}

	internal byte* Buffer
	{
		 get { } //Length: 80
	}

	public int Capacity
	{
		 get { } //Length: 80
		 set { } //Length: 4
	}

	private IEnumerable<T> Elements
	{
		 get { } //Length: 56
	}

	public bool IsEmpty
	{
		 get { } //Length: 84
	}

	public T Item
	{
		 get { } //Length: 144
		 set { } //Length: 148
	}

	internal ushort length
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int Length
	{
		 get { } //Length: 44
		 set { } //Length: 56
	}

	internal int LengthInBytes
	{
		 get { } //Length: 76
	}

	public FixedList128Bytes`1(in FixedList512Bytes<T> other) { }

	public FixedList128Bytes`1(in FixedList4096Bytes<T> other) { }

	public FixedList128Bytes`1(in FixedList64Bytes<T> other) { }

	public FixedList128Bytes`1(in FixedList32Bytes<T> other) { }

	public void Add(in T item) { }

	public void AddNoResize(in T item) { }

	public void AddRange(ReadOnlySpan<T> roSpan) { }

	public void AddRange(void* ptr, int length) { }

	public void AddRangeNoResize(ReadOnlySpan<T> roSpan) { }

	public void AddRangeNoResize(void* ptr, int length) { }

	public void AddReplicate(in T value, int count) { }

	public ReadOnlySpan<T> AsReadOnlySpan() { }

	public Span<T> AsSpan() { }

	public void Clear() { }

	public int CompareTo(FixedList512Bytes<T> other) { }

	public int CompareTo(FixedList32Bytes<T> other) { }

	public int CompareTo(FixedList128Bytes<T> other) { }

	public int CompareTo(FixedList64Bytes<T> other) { }

	public int CompareTo(FixedList4096Bytes<T> other) { }

	public T ElementAt(int index) { }

	public bool Equals(FixedList32Bytes<T> other) { }

	public bool Equals(FixedList64Bytes<T> other) { }

	public bool Equals(FixedList4096Bytes<T> other) { }

	public override bool Equals(object obj) { }

	public bool Equals(FixedList128Bytes<T> other) { }

	public bool Equals(FixedList512Bytes<T> other) { }

	internal byte* get_buffer() { }

	internal byte* get_Buffer() { }

	public int get_Capacity() { }

	private IEnumerable<T> get_Elements() { }

	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	internal ushort get_length() { }

	public int get_Length() { }

	internal int get_LengthInBytes() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public T* GetUnsafePtr() { }

	public T* GetUnsafeReadOnlyPtr() { }

	internal int Initialize(in FixedList4096Bytes<T> other) { }

	internal int Initialize(in FixedList64Bytes<T> other) { }

	internal int Initialize(in FixedList512Bytes<T> other) { }

	internal int Initialize(in FixedList32Bytes<T> other) { }

	public void Insert(int index, in T item) { }

	public void InsertRange(int index, int count) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

	public static bool op_Equality(in FixedList128Bytes<T> a, in FixedList128Bytes<T> b) { }

	public static bool op_Equality(in FixedList128Bytes<T> a, in FixedList4096Bytes<T> b) { }

	public static bool op_Equality(in FixedList128Bytes<T> a, in FixedList512Bytes<T> b) { }

	public static bool op_Equality(in FixedList128Bytes<T> a, in FixedList32Bytes<T> b) { }

	public static bool op_Equality(in FixedList128Bytes<T> a, in FixedList64Bytes<T> b) { }

	public static FixedList128Bytes<T> op_Implicit(in FixedList512Bytes<T> other) { }

	public static FixedList128Bytes<T> op_Implicit(in FixedList4096Bytes<T> other) { }

	public static FixedList128Bytes<T> op_Implicit(in FixedList32Bytes<T> other) { }

	public static Span<T> op_Implicit(in FixedList128Bytes<T> container) { }

	public static ReadOnlySpan<T> op_Implicit(in FixedList128Bytes<T> container) { }

	public static FixedList128Bytes<T> op_Implicit(in FixedList64Bytes<T> other) { }

	public static bool op_Inequality(in FixedList128Bytes<T> a, in FixedList128Bytes<T> b) { }

	public static bool op_Inequality(in FixedList128Bytes<T> a, in FixedList64Bytes<T> b) { }

	public static bool op_Inequality(in FixedList128Bytes<T> a, in FixedList32Bytes<T> b) { }

	public static bool op_Inequality(in FixedList128Bytes<T> a, in FixedList512Bytes<T> b) { }

	public static bool op_Inequality(in FixedList128Bytes<T> a, in FixedList4096Bytes<T> b) { }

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

	public T[] ToArray() { }

	public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

}

