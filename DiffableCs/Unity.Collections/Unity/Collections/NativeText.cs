namespace Unity.Collections;

public struct NativeText : T, List<BsonProperty>, T, List<DataRow>, T, List<DataTable>, T, List<DataViewListener>, T, List<DebugInfo>, T, List<DebugRenderSetup>, T, List<DecalDrawCallChunk>, T, List<DecalEntityChunk>, T, List<DeepLink>, T
{
	public struct Enumerator : T, List<ValueTuple<int, int, int, int>>, T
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

		private void CheckBeginForEachIndex(int forEachIndex) { }

		private void CheckEndForEachIndex() { }

		private void CheckNotReadingOutOfBounds(int size) { }

		private void CheckRead() { }

		private void CheckReadSize(int size) { }

		public int Count() { }

		public void EndForEachIndex() { }

		public int get_ForEachCount() { }

		public int get_RemainingItemCount() { }

		public Reader GetUnsafeReader() { }

		public T Peek() { }

		public T Read() { }

		public byte* ReadUnsafePtr(int size) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal UnsafeText* m_Data; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 96
		 set { } //Length: 8
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		 get { } //Length: 196
	}

	public byte Item
	{
		 get { } //Length: 68
		 set { } //Length: 80
	}

	public int Length
	{
		 get { } //Length: 96
		 set { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 4
	}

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

	public NativeText(string source, AllocatorHandle allocator) { }

	public NativeText(in FixedString32Bytes source, Allocator allocator) { }

	public void Add(in byte value) { }

	public ReadOnly AsReadOnly() { }

	private void CheckIndexInRange(int index) { }

	internal static void CheckNull(void* dataPtr) { }

	private void CheckRead() { }

	private void CheckWrite() { }

	private void CheckWriteAndBumpSecondaryVersion() { }

	public void Clear() { }

	public int CompareTo(FixedString64Bytes other) { }

	public int CompareTo(FixedString4096Bytes other) { }

	public int CompareTo(FixedString512Bytes other) { }

	public int CompareTo(FixedString128Bytes other) { }

	public int CompareTo(FixedString32Bytes other) { }

	public int CompareTo(NativeText other) { }

	public int CompareTo(string other) { }

	public int CompareTo(ReadOnly other) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public byte ElementAt(int index) { }

	public override bool Equals(object other) { }

	public bool Equals(FixedString4096Bytes other) { }

	public bool Equals(NativeText other) { }

	public bool Equals(string other) { }

	public bool Equals(FixedString512Bytes other) { }

	public bool Equals(ReadOnly other) { }

	public bool Equals(FixedString128Bytes other) { }

	public bool Equals(FixedString32Bytes other) { }

	public bool Equals(FixedString64Bytes other) { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public byte get_Item(int index) { }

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

	private void ThrowCopyError(CopyError error, string source) { }

	public override string ToString() { }

	public bool TryResize(int newLength, NativeArrayOptions clearOptions = null) { }

}

