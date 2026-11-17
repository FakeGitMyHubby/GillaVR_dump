namespace Unity.Collections;

[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility]
public struct FixedString128Bytes : Func<IAudioDesc>, T, Func<IAudioDesc>, T, Func<IAudioDesc>, T, Func<IPropertyBag>, T, Func<InputControlLayout>, T, Func<IReferenceResolver>, T, Func<InputDevice>, T, Func<Light>
{
	public struct Enumerator : T
	{
		private FixedString64Bytes target; //Field offset: 0x0
		private int offset; //Field offset: 0x40
		private Rune current; //Field offset: 0x44

		public Rune Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public Enumerator(FixedString64Bytes other) { }

		public void Dispose() { }

		public Rune get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal const ushort utf8MaxLengthInBytes = null; //Field offset: 0x0
	[SerializeField]
	internal ushort utf8LengthInBytes; //Field offset: 0x0
	[SerializeField]
	internal FixedBytes126 bytes; //Field offset: 0x2

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public byte Item
	{
		[IsReadOnly]
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public static int UTF8MaxLengthInBytes
	{
		 get { } //Length: 8
	}

	[CreateProperty]
	[EditorBrowsable(1)]
	[ExcludeFromBurstCompatTesting("Returns managed string")]
	public string Value
	{
		 get { } //Length: 4
	}

	public FixedString128Bytes(in FixedString64Bytes other) { }

	public FixedString128Bytes(in FixedString128Bytes other) { }

	public FixedString128Bytes(in FixedString32Bytes other) { }

	public FixedString128Bytes(in UnsafeText other) { }

	public FixedString128Bytes(ReadOnly other) { }

	public FixedString128Bytes(in FixedString512Bytes other) { }

	public FixedString128Bytes(Rune rune, int count = null) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public FixedString128Bytes(string source) { }

	public FixedString128Bytes(in FixedString4096Bytes other) { }

	public void Add(in byte value) { }

	public FixedList128Bytes<byte> AsFixedList() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckCapacityInRange(int capacity) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckCopyError(CopyError error, string source) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckFormatError(FormatError error) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	[IsReadOnly]
	private void CheckIndexInRange(int index) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckLengthInRange(int length) { }

	public void Clear() { }

	public int CompareTo(FixedString4096Bytes other) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public int CompareTo(string other) { }

	public int CompareTo(FixedString64Bytes other) { }

	public int CompareTo(FixedString128Bytes other) { }

	public int CompareTo(FixedString512Bytes other) { }

	public int CompareTo(FixedString32Bytes other) { }

	public byte ElementAt(int index) { }

	public bool Equals(FixedString32Bytes other) { }

	public bool Equals(FixedString128Bytes other) { }

	public bool Equals(FixedString64Bytes other) { }

	public bool Equals(FixedString4096Bytes other) { }

	public bool Equals(FixedString512Bytes other) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public bool Equals(string other) { }

	[ExcludeFromBurstCompatTesting("Takes managed object")]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	[IsReadOnly]
	public byte get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	public static int get_UTF8MaxLengthInBytes() { }

	public string get_Value() { }

	public Enumerator GetEnumerator() { }

	public override int GetHashCode() { }

	[IsReadOnly]
	public byte* GetUnsafePtr() { }

	internal FormatError Initialize(in FixedString64Bytes other) { }

	internal FormatError Initialize(in FixedString128Bytes other) { }

	internal FormatError Initialize(in FixedString32Bytes other) { }

	internal FormatError Initialize(byte* srcBytes, int srcLength) { }

	internal FormatError Initialize(Rune rune, int count = null) { }

	internal FormatError Initialize(in FixedString512Bytes other) { }

	internal FormatError Initialize(in FixedString4096Bytes other) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	internal CopyError Initialize(string source) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public static bool op_Equality(in FixedString128Bytes a, string b) { }

	public static bool op_Equality(in FixedString128Bytes a, in FixedString4096Bytes b) { }

	public static bool op_Equality(in FixedString128Bytes a, in FixedString64Bytes b) { }

	public static bool op_Equality(in FixedString128Bytes a, in FixedString512Bytes b) { }

	public static bool op_Equality(in FixedString128Bytes a, in FixedString32Bytes b) { }

	public static bool op_Equality(in FixedString128Bytes a, in FixedString128Bytes b) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public static FixedString128Bytes op_Implicit(string b) { }

	public static FixedString4096Bytes op_Implicit(in FixedString128Bytes fs) { }

	public static FixedString512Bytes op_Implicit(in FixedString128Bytes fs) { }

	public static bool op_Inequality(in FixedString128Bytes a, in FixedString32Bytes b) { }

	public static bool op_Inequality(in FixedString128Bytes a, in FixedString64Bytes b) { }

	public static bool op_Inequality(in FixedString128Bytes a, in FixedString128Bytes b) { }

	public static bool op_Inequality(in FixedString128Bytes a, in FixedString4096Bytes b) { }

	public static bool op_Inequality(in FixedString128Bytes a, in FixedString512Bytes b) { }

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public static bool op_Inequality(in FixedString128Bytes a, string b) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, byte value) { }

	public void set_Length(int value) { }

	[ExcludeFromBurstCompatTesting("Returns managed string")]
	public override string ToString() { }

	public bool TryResize(int newLength, NativeArrayOptions clearOptions = null) { }

}

