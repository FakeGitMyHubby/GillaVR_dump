namespace Unity.Collections;

public struct UnsafeQueue`1 : List<DeviceInfo>, T
{
	public struct Enumerator : T, List<Delegate>, T
	{
		internal UnsafeQueueBlockHeader* m_FirstBlock; //Field offset: 0x0
		internal UnsafeQueueBlockHeader* m_Block; //Field offset: 0x0
		internal int m_ResetIndex; //Field offset: 0x0
		internal int m_Index; //Field offset: 0x0
		private T value; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 104
		}

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct ReadOnly : List<DeletedPropertyDetails>, T
	{
		private UnsafeQueueData* m_Buffer; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 80
		}

		public bool IsCreated
		{
			 get { } //Length: 16
		}

		public T Item
		{
			 get { } //Length: 80
		}

		internal ReadOnly(ref UnsafeQueue<T> data) { }

		public int get_Count() { }

		public bool get_IsCreated() { }

		public T get_Item(int index) { }

		public Enumerator<T> GetEnumerator() { }

		public bool IsEmpty() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private void ThrowIndexOutOfRangeException(int index) { }

		private bool TryGetValue(int index, out T item) { }

	}

	public struct Rune
	{
		public int value; //Field offset: 0x0

		public Rune(int codepoint) { }

		public override bool Equals(object obj) { }

		public override int GetHashCode() { }

		internal bool IsAscii() { }

		public static bool IsDigit(Rune r) { }

		internal bool IsDigit() { }

		internal bool IsLatin1() { }

		internal bool IsWhiteSpace() { }

		public int LengthInUtf8Bytes() { }

		public static bool op_Equality(Rune lhs, Rune rhs) { }

		public static Rune op_Implicit(char codepoint) { }

		public static bool op_Inequality(Rune lhs, Rune rhs) { }

		internal Rune ToLowerAscii() { }

		internal Rune ToUpperAscii() { }

	}

	internal UnsafeQueueData* m_Buffer; //Field offset: 0x0
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 80
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public UnsafeQueue`1(AllocatorHandle allocator) { }

	internal static UnsafeQueue<T>* Alloc(AllocatorHandle allocator) { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	private void CheckNotEmpty() { }

	public void Clear() { }

	public T Dequeue() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Enqueue(T value) { }

	internal static void Free(UnsafeQueue<T>* data) { }

	public int get_Count() { }

	public bool get_IsCreated() { }

	public bool IsEmpty() { }

	public T Peek() { }

	private static void ThrowEmpty() { }

	public NativeArray<T> ToArray(AllocatorHandle allocator) { }

	public bool TryDequeue(out T item) { }

}

