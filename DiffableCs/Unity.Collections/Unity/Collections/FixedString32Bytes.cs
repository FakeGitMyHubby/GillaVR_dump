namespace Unity.Collections;

public struct FixedString32Bytes : T, List<T>, T, List<TSource>, T, List<TSource>, T, List<TResult>, T, List<TResult>, T, List<ParamType>, T, List<PassData>, T
{
	public struct Enumerator : T, List<TRenderPipeline>, T
	{
		private FixedList4096Bytes<U> m_List; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public U Current
		{
			 get { } //Length: 160
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 248
		}

		public Enumerator(ref FixedList4096Bytes<U> list) { }

		public void Dispose() { }

		public U get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal const ushort utf8MaxLengthInBytes = null; //Field offset: 0x0
	internal ushort utf8LengthInBytes; //Field offset: 0x0
	internal FixedBytes30 bytes; //Field offset: 0x2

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

	public FixedString32Bytes(in FixedString64Bytes other) { }

	public FixedString32Bytes(in FixedString128Bytes other) { }

	public FixedString32Bytes(in FixedString32Bytes other) { }

	public FixedString32Bytes(in UnsafeText other) { }

	public FixedString32Bytes(ReadOnly other) { }

	public FixedString32Bytes(in FixedString512Bytes other) { }

	public FixedString32Bytes(Rune rune, int count = null) { }

	public FixedString32Bytes(string source) { }

	public FixedString32Bytes(in FixedString4096Bytes other) { }

	public void Add(in byte value) { }

	public FixedList32Bytes<byte> AsFixedList() { }

	private void CheckCapacityInRange(int capacity) { }

	private static void CheckCopyError(CopyError error, string source) { }

	private static void CheckFormatError(FormatError error) { }

	private void CheckIndexInRange(int index) { }

	private void CheckLengthInRange(int length) { }

	public void Clear() { }

	public int CompareTo(FixedString4096Bytes other) { }

	public int CompareTo(string other) { }

	public int CompareTo(FixedString64Bytes other) { }

	public int CompareTo(FixedString128Bytes other) { }

	public int CompareTo(FixedString32Bytes other) { }

	public int CompareTo(FixedString512Bytes other) { }

	public byte ElementAt(int index) { }

	public bool Equals(FixedString512Bytes other) { }

	public bool Equals(FixedString128Bytes other) { }

	public bool Equals(FixedString32Bytes other) { }

	public bool Equals(FixedString64Bytes other) { }

	public bool Equals(string other) { }

	public bool Equals(FixedString4096Bytes other) { }

	public override bool Equals(object obj) { }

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

	internal FormatError Initialize(in FixedString512Bytes other) { }

	internal FormatError Initialize(Rune rune, int count = null) { }

	internal FormatError Initialize(byte* srcBytes, int srcLength) { }

	internal FormatError Initialize(in FixedString64Bytes other) { }

	internal FormatError Initialize(in FixedString32Bytes other) { }

	internal FormatError Initialize(in FixedString128Bytes other) { }

	public static bool op_Equality(in FixedString32Bytes a, in FixedString32Bytes b) { }

	public static bool op_Equality(in FixedString32Bytes a, string b) { }

	public static bool op_Equality(in FixedString32Bytes a, in FixedString4096Bytes b) { }

	public static bool op_Equality(in FixedString32Bytes a, in FixedString64Bytes b) { }

	public static bool op_Equality(in FixedString32Bytes a, in FixedString128Bytes b) { }

	public static bool op_Equality(in FixedString32Bytes a, in FixedString512Bytes b) { }

	public static FixedString64Bytes op_Implicit(in FixedString32Bytes fs) { }

	public static FixedString128Bytes op_Implicit(in FixedString32Bytes fs) { }

	public static FixedString4096Bytes op_Implicit(in FixedString32Bytes fs) { }

	public static FixedString512Bytes op_Implicit(in FixedString32Bytes fs) { }

	public static FixedString32Bytes op_Implicit(string b) { }

	public static bool op_Inequality(in FixedString32Bytes a, in FixedString64Bytes b) { }

	public static bool op_Inequality(in FixedString32Bytes a, in FixedString32Bytes b) { }

	public static bool op_Inequality(in FixedString32Bytes a, in FixedString128Bytes b) { }

	public static bool op_Inequality(in FixedString32Bytes a, string b) { }

	public static bool op_Inequality(in FixedString32Bytes a, in FixedString4096Bytes b) { }

	public static bool op_Inequality(in FixedString32Bytes a, in FixedString512Bytes b) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, byte value) { }

	public void set_Length(int value) { }

	public override string ToString() { }

	public bool TryResize(int newLength, NativeArrayOptions clearOptions = null) { }

}

