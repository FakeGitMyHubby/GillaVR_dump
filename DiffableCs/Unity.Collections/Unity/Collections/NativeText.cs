namespace Unity.Collections;

[DebuggerDisplay("Length = {Length}")]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility]
[NativeContainer]
public struct NativeText : Func<TMiddle, TResult>, T, Func<TResult, TResult2>, T, Func<TResult, bool>, T, Func<TResult, TResult2>, T, Func<TResult, bool>, T, Func<TResult, TResult2>, T, Func<TResult, bool>, T, Func<Dictionary<Vertex, int>, IEnumerable<Vertex>>, T, Func<IGrouping<string, GillaItem>, ValueTuple<string, int>>, T, Func<KeyValuePair<TKey, TValue>, Tuple<TKey, TValue>>
{
	public struct Enumerator : Func<TSource, TResult>, T, Func<TSource, bool>
	{
		private ReadOnly target; //Field offset: 0x0
		private int offset; //Field offset: 0x8
		private Rune current; //Field offset: 0xC

		public Rune Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public Enumerator(NativeText source) { }

		public Enumerator(ReadOnly source) { }

		public void Dispose() { }

		public Rune get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[GenerateTestsForBurstCompatibility]
	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct Reader
	{
		private Reader m_Reader; //Field offset: 0x0

		public int ForEachCount
		{
			 get { } //Length: 4
		}

		public int RemainingItemCount
		{
			 get { } //Length: 8
		}

		internal Reader(ref NativeStream stream) { }

		public int BeginForEachIndex(int foreachIndex) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckBeginForEachIndex(int forEachIndex) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckEndForEachIndex() { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckNotReadingOutOfBounds(int size) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckRead() { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckReadSize(int size) { }

		public int Count() { }

		public void EndForEachIndex() { }

		public int get_ForEachCount() { }

		public int get_RemainingItemCount() { }

		public Reader GetUnsafeReader() { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public T Peek() { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public T Read() { }

		public byte* ReadUnsafePtr(int size) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal UnsafeText* m_Data; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 96
		 set { } //Length: 8
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 196
	}

	public byte Item
	{
		 get { } //Length: 68
		 set { } //Length: 80
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 96
		 set { } //Length: 8
	}

	[CreateProperty]
	[EditorBrowsable(1)]
	[ExcludeFromBurstCompatTesting("Returns managed string")]
	public string Value
	{
		 get { } //Length: 4
	}

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public NativeText(string source, Allocator allocator) { }

	public NativeText(in FixedString4096Bytes source, AllocatorHandle allocator) { }

	public NativeText(in FixedString512Bytes source, Allocator allocator) { }

	public NativeText(in FixedString512Bytes source, AllocatorHandle allocator) { }

	public NativeText(in FixedString128Bytes source, Allocator allocator) { }

	public NativeText(in FixedString128Bytes source, AllocatorHandle allocator) { }

	public NativeText(in FixedString64Bytes source, Allocator allocator) { }

	public NativeText(in FixedString4096Bytes source, Allocator allocator) { }

	public NativeText(in FixedString64Bytes source, AllocatorHandle allocator) { }

	public NativeText(in FixedString32Bytes source, AllocatorHandle allocator) { }

	public NativeText(AllocatorHandle allocator) { }

	public NativeText(Allocator allocator) { }

	public NativeText(int capacity, AllocatorHandle allocator) { }

	public NativeText(int capacity, Allocator allocator) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public NativeText(string source, AllocatorHandle allocator) { }

	public NativeText(in FixedString32Bytes source, Allocator allocator) { }

	public void Add(in byte value) { }

	public ReadOnly AsReadOnly() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckIndexInRange(int index) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckNull(void* dataPtr) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[IsReadOnly]
	private void CheckRead() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckWrite() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[IsReadOnly]
	private void CheckWriteAndBumpSecondaryVersion() { }

	public void Clear() { }

	public int CompareTo(FixedString64Bytes other) { }

	public int CompareTo(FixedString4096Bytes other) { }

	public int CompareTo(FixedString512Bytes other) { }

	public int CompareTo(FixedString128Bytes other) { }

	public int CompareTo(FixedString32Bytes other) { }

	public int CompareTo(NativeText other) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public int CompareTo(string other) { }

	public int CompareTo(ReadOnly other) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public byte ElementAt(int index) { }

	[ExcludeFromBurstCompatTesting("Takes managed object")]
	public override bool Equals(object other) { }

	public bool Equals(FixedString4096Bytes other) { }

	public bool Equals(NativeText other) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public bool Equals(string other) { }

	public bool Equals(FixedString512Bytes other) { }

	public bool Equals(ReadOnly other) { }

	public bool Equals(FixedString128Bytes other) { }

	public bool Equals(FixedString32Bytes other) { }

	public bool Equals(FixedString64Bytes other) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	public byte get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	public string get_Value() { }

	public Enumerator GetEnumerator() { }

	public override int GetHashCode() { }

	public byte* GetUnsafePtr() { }

	public static bool op_Equality(in NativeText a, in FixedString4096Bytes b) { }

	public static bool op_Equality(in NativeText a, in FixedString64Bytes b) { }

	public static bool op_Equality(in NativeText a, in FixedString512Bytes b) { }

	public static bool op_Equality(in NativeText a, in FixedString32Bytes b) { }

	public static bool op_Equality(in NativeText a, in FixedString128Bytes b) { }

	public static bool op_Inequality(in NativeText a, in FixedString512Bytes b) { }

	public static bool op_Inequality(in NativeText a, in FixedString4096Bytes b) { }

	public static bool op_Inequality(in NativeText a, in FixedString32Bytes b) { }

	public static bool op_Inequality(in NativeText a, in FixedString128Bytes b) { }

	public static bool op_Inequality(in NativeText a, in FixedString64Bytes b) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, byte value) { }

	public void set_Length(int value) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void ThrowCopyError(CopyError error, string source) { }

	[ExcludeFromBurstCompatTesting("Returns managed string")]
	public override string ToString() { }

	public bool TryResize(int newLength, NativeArrayOptions clearOptions = null) { }

}

