namespace System.Numerics;

[DefaultMember("Item")]
[Intrinsic]
public struct Vector`1 : T, MessageType
{
	private delegate StaticGetter`1
	{

		public StaticGetter`1(object object, nint method) { }

		public virtual R Invoke() { }

	}

	private static readonly int s_count; //Field offset: 0x0
	private static readonly Vector<T> s_zero; //Field offset: 0x0
	private static readonly Vector<T> s_one; //Field offset: 0x0
	private static readonly Vector<T> s_allOnes; //Field offset: 0x0
	private Register register; //Field offset: 0x0

	public static int Count
	{
		[Intrinsic]
		 get { } //Length: 92
	}

	public T Item
	{
		[Intrinsic]
		 get { } //Length: 308
	}

	public static Vector<T> Zero
	{
		[Intrinsic]
		 get { } //Length: 92
	}

	private static Vector`1() { }

	[Intrinsic]
	public Vector`1(T value) { }

	internal Vector`1(void* dataPointer) { }

	internal Vector`1(void* dataPointer, int offset) { }

	private Vector`1(ref Register existingRegister) { }

	[Intrinsic]
	internal static Vector<T> Equals(Vector<T> left, Vector<T> right) { }

	[Intrinsic]
	public bool Equals(Vector<T> other) { }

	public override bool Equals(object obj) { }

	[Intrinsic]
	public static int get_Count() { }

	[Intrinsic]
	public T get_Item(int index) { }

	[Intrinsic]
	public static Vector<T> get_Zero() { }

	private static T GetAllBitsSetValue() { }

	public override int GetHashCode() { }

	private static T GetOneValue() { }

	private static int InitializeCount() { }

	public static bool op_Equality(Vector<T> left, Vector<T> right) { }

	[CLSCompliant(False)]
	[Intrinsic]
	public static Vector<ulong> op_Explicit(Vector<T> value) { }

	public static bool op_Inequality(Vector<T> left, Vector<T> right) { }

	private static bool ScalarEquals(T left, T right) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

