namespace Unity.Collections;

public struct NativeArray`1 : T, JaggedSpan<EntityId>, T, JaggedSpan<short>
{
	public struct Enumerator : Iterator<TSource>, T, Iterator<TSource>
	{
		private ReadOnly<U> m_Array; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0
		private U value; //Field offset: 0x0

		public U Current
		{
			 get { } //Length: 20
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		public Enumerator(in ReadOnly<U> array) { }

		public void Dispose() { }

		public U get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct Enumerator : T, Iterator<TSource>, T
	{
		private NativeArray<U> m_Array; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0
		private U value; //Field offset: 0x0

		public U Current
		{
			 get { } //Length: 20
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		public Enumerator(ref NativeArray<U> array) { }

		public void Dispose() { }

		public U get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal void* m_Buffer; //Field offset: 0x0
	internal int m_Length; //Field offset: 0x0
	internal Allocator m_AllocatorLabel; //Field offset: 0x0

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public T Item
	{
		 get { } //Length: 80
		 set { } //Length: 100
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public NativeArray`1(int length, Allocator allocator, NativeArrayOptions options = null) { }

	public NativeArray`1(int length, MemoryLabel label, NativeArrayOptions options = null) { }

	public NativeArray`1(T[] array, Allocator allocator) { }

	public NativeArray`1(NativeArray<T> array, Allocator allocator) { }

	private static void Allocate(int length, Allocator allocator, MemoryLabel label, out NativeArray<T> array) { }

	public ReadOnly<T> AsReadOnly() { }

	public ReadOnlySpan<T> AsReadOnlySpan() { }

	public Span<T> AsSpan() { }

	public static void Copy(NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length) { }

	public static void Copy(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	public static void Copy(NativeArray<T> src, T[] dst, int length) { }

	public static void Copy(NativeArray<T> src, NativeArray<T> dst, int length) { }

	public static void Copy(NativeArray<T> src, T[] dst) { }

	public static void Copy(T[] src, NativeArray<T> dst) { }

	public static void Copy(NativeArray<T> src, NativeArray<T> dst) { }

	public void CopyFrom(T[] array) { }

	public void CopyFrom(NativeArray<T> array) { }

	private static void CopySafe(NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length) { }

	private static void CopySafe(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	private static void CopySafe(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	public void CopyTo(T[] array) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public bool Equals(NativeArray<T> other) { }

	public override bool Equals(object obj) { }

	public bool get_IsCreated() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public NativeArray<T> GetSubArray(int start, int length) { }

	private NativeArray<T> InternalReinterpret(int length) { }

	public static bool op_Equality(NativeArray<T> left, NativeArray<T> right) { }

	public static Span<T> op_Implicit(in NativeArray<T> source) { }

	public static ReadOnlySpan<T> op_Implicit(in NativeArray<T> source) { }

	public NativeArray<T> Reinterpret() { }

	public NativeArray<U> Reinterpret(int expectedTypeSize) { }

	public void set_Item(int index, T value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

}

