namespace Unity.Collections;

public struct FixedString4096Bytes : T, List<SimpleTuple<FaceRebuildData, List<int>>>, T, List<Stack<ResourceHandle>>, T, List<SubsystemEntry<TInitDelegate, TCleanupDelegate>>, T, List<ValueTuple<Camera, XRPass>>, T, List<ValueTuple<GameObject, bool>>, T, List<ValueTuple<GameObject, GoreSection>>, T, List<ValueTuple<GameObject, SkinnedMeshRenderer>>, T
{
	public struct Enumerator : List<NativeSlice<ushort>>
	{
		private FixedString512Bytes target; //Field offset: 0x0
		private int offset; //Field offset: 0x200
		private Rune current; //Field offset: 0x204

		public Rune Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public Enumerator(FixedString512Bytes other) { }

		public void Dispose() { }

		public Rune get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal const ushort utf8MaxLengthInBytes = null; //Field offset: 0x0
	internal ushort utf8LengthInBytes; //Field offset: 0x0
	internal FixedBytes4094 bytes; //Field offset: 0x2

	public int Capacity
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public byte Item
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public int Length
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public static int UTF8MaxLengthInBytes
	{
		 get { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 4
	}

	public FixedString4096Bytes(in FixedString64Bytes other) { }

	public FixedString4096Bytes(in FixedString4096Bytes other) { }

	public FixedString4096Bytes(in FixedString512Bytes other) { }

	public FixedString4096Bytes(in FixedString128Bytes other) { }

	public FixedString4096Bytes(in FixedString32Bytes other) { }

	public FixedString4096Bytes(in UnsafeText other) { }

	public FixedString4096Bytes(ReadOnly other) { }

	public FixedString4096Bytes(Rune rune, int count = null) { }

	public FixedString4096Bytes(string source) { }

	public void Add(in byte value) { }

	public FixedList4096Bytes<byte> AsFixedList() { }

	private void CheckCapacityInRange(int capacity) { }

	private static void CheckCopyError(CopyError error, string source) { }

	private static void CheckFormatError(FormatError error) { }

	private void CheckIndexInRange(int index) { }

	private void CheckLengthInRange(int length) { }

	public void Clear() { }

	public int CompareTo(FixedString32Bytes other) { }

	public int CompareTo(string other) { }

	public int CompareTo(FixedString64Bytes other) { }

	public int CompareTo(FixedString512Bytes other) { }

	public int CompareTo(FixedString128Bytes other) { }

	public int CompareTo(FixedString4096Bytes other) { }

	public byte ElementAt(int index) { }

	public bool Equals(FixedString128Bytes other) { }

	public bool Equals(FixedString32Bytes other) { }

	public bool Equals(FixedString512Bytes other) { }

	public bool Equals(FixedString64Bytes other) { }

	public override bool Equals(object obj) { }

	public bool Equals(string other) { }

	public bool Equals(FixedString4096Bytes other) { }

	public int get_Capacity() { }

	public bool get_IsEmpty() { }

	public byte get_Item(int index) { }

	public int get_Length() { }

	public static int get_UTF8MaxLengthInBytes() { }

	public string get_Value() { }

	public Enumerator GetEnumerator() { }

	public override int GetHashCode() { }

	public byte* GetUnsafePtr() { }

	internal FormatError Initialize(in FixedString4096Bytes other) { }

	internal CopyError Initialize(string source) { }

	internal FormatError Initialize(Rune rune, int count = null) { }

	internal FormatError Initialize(byte* srcBytes, int srcLength) { }

	internal FormatError Initialize(in FixedString32Bytes other) { }

	internal FormatError Initialize(in FixedString128Bytes other) { }

	internal FormatError Initialize(in FixedString64Bytes other) { }

	internal FormatError Initialize(in FixedString512Bytes other) { }

	public static bool op_Equality(in FixedString4096Bytes a, in FixedString512Bytes b) { }

	public static bool op_Equality(in FixedString4096Bytes a, in FixedString64Bytes b) { }

	public static bool op_Equality(in FixedString4096Bytes a, in FixedString128Bytes b) { }

	public static bool op_Equality(in FixedString4096Bytes a, in FixedString4096Bytes b) { }

	public static bool op_Equality(in FixedString4096Bytes a, string b) { }

	public static bool op_Equality(in FixedString4096Bytes a, in FixedString32Bytes b) { }

	public static FixedString4096Bytes op_Implicit(string b) { }

	public static bool op_Inequality(in FixedString4096Bytes a, in FixedString4096Bytes b) { }

	public static bool op_Inequality(in FixedString4096Bytes a, in FixedString32Bytes b) { }

	public static bool op_Inequality(in FixedString4096Bytes a, string b) { }

	public static bool op_Inequality(in FixedString4096Bytes a, in FixedString128Bytes b) { }

	public static bool op_Inequality(in FixedString4096Bytes a, in FixedString512Bytes b) { }

	public static bool op_Inequality(in FixedString4096Bytes a, in FixedString64Bytes b) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, byte value) { }

	public void set_Length(int value) { }

	public override string ToString() { }

	public bool TryResize(int newLength, NativeArrayOptions clearOptions = null) { }

}

