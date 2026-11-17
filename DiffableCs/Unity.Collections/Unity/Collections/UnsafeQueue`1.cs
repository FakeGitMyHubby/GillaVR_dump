namespace Unity.Collections;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
public struct UnsafeQueue`1 : T, Func<KeyValuePair<string, JsonSchemaModel>, bool>
{
	public struct Enumerator : Func<KeyValuePair<Edge, List<Face>>, Face>, T, Func<KeyValuePair<string, JsonSchemaModel>, string>
	{
		[NativeDisableUnsafePtrRestriction]
		internal UnsafeQueueBlockHeader* m_FirstBlock; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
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

	[DefaultMember("Item")]
	public struct ReadOnly : T, Func<KeyValuePair<string, object>, string>
	{
		[NativeDisableUnsafePtrRestriction]
		private UnsafeQueueData* m_Buffer; //Field offset: 0x0

		public int Count
		{
			[IsReadOnly]
			 get { } //Length: 80
		}

		public bool IsCreated
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public T Item
		{
			[IsReadOnly]
			 get { } //Length: 80
		}

		internal ReadOnly(ref UnsafeQueue<T> data) { }

		[IsReadOnly]
		public int get_Count() { }

		[IsReadOnly]
		public bool get_IsCreated() { }

		[IsReadOnly]
		public T get_Item(int index) { }

		[IsReadOnly]
		public Enumerator<T> GetEnumerator() { }

		[IsReadOnly]
		public bool IsEmpty() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		[IsReadOnly]
		private void ThrowIndexOutOfRangeException(int index) { }

		[IsReadOnly]
		private bool TryGetValue(int index, out T item) { }

	}

	[GenerateTestsForBurstCompatibility]
	public struct Rune
	{
		public int value; //Field offset: 0x0

		public Rune(int codepoint) { }

		[ExcludeFromBurstCompatTesting("Takes managed object")]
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

	[NativeDisableUnsafePtrRestriction]
	internal UnsafeQueueData* m_Buffer; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x0

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 80
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public UnsafeQueue`1(AllocatorHandle allocator) { }

	internal static UnsafeQueue<T>* Alloc(AllocatorHandle allocator) { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckNotEmpty() { }

	public void Clear() { }

	public T Dequeue() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Enqueue(T value) { }

	internal static void Free(UnsafeQueue<T>* data) { }

	[IsReadOnly]
	public int get_Count() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool IsEmpty() { }

	public T Peek() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void ThrowEmpty() { }

	public NativeArray<T> ToArray(AllocatorHandle allocator) { }

	public bool TryDequeue(out T item) { }

}

