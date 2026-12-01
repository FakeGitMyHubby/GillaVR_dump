namespace System.Numerics;

public struct Vector`1 : T, IEncoderDirect<short[]>
{
	private delegate StaticGetter`1
	{

		public StaticGetter`1(object object, nint method) { }

		public virtual T Invoke() { }

	}

	private static readonly int s_count; //Field offset: 0x0
	private static readonly Vector<R> s_zero; //Field offset: 0x0
	private static readonly Vector<R> s_one; //Field offset: 0x0
	private static readonly Vector<R> s_allOnes; //Field offset: 0x0
	private Register register; //Field offset: 0x0

	public static int Count
	{
		 get { } //Length: 92
	}

	public R Item
	{
		 get { } //Length: 308
	}

	public static Vector<R> Zero
	{
		 get { } //Length: 92
	}

	private static Vector`1() { }

	public Vector`1(R value) { }

	internal Vector`1(void* dataPointer) { }

	internal Vector`1(void* dataPointer, int offset) { }

	private Vector`1(ref Register existingRegister) { }

	internal static Vector<R> Equals(Vector<R> left, Vector<R> right) { }

	public bool Equals(Vector<R> other) { }

	public override bool Equals(object obj) { }

	public static int get_Count() { }

	public R get_Item(int index) { }

	public static Vector<R> get_Zero() { }

	private static R GetAllBitsSetValue() { }

	public override int GetHashCode() { }

	private static R GetOneValue() { }

	private static int InitializeCount() { }

	public static bool op_Equality(Vector<R> left, Vector<R> right) { }

	public static Vector<ulong> op_Explicit(Vector<R> value) { }

	public static bool op_Inequality(Vector<R> left, Vector<R> right) { }

	private static bool ScalarEquals(R left, R right) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

