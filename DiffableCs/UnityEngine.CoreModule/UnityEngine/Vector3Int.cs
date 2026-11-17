namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[UsedByNativeCode]
public struct Vector3Int : T, Action<Object[], nint, nint, int, int, Action<TypeDispatchData>>
{
	private static readonly Vector3Int s_Zero; //Field offset: 0x0
	private static readonly Vector3Int s_One; //Field offset: 0xC
	private static readonly Vector3Int s_Up; //Field offset: 0x18
	private static readonly Vector3Int s_Down; //Field offset: 0x24
	private static readonly Vector3Int s_Left; //Field offset: 0x30
	private static readonly Vector3Int s_Right; //Field offset: 0x3C
	private static readonly Vector3Int s_Forward; //Field offset: 0x48
	private static readonly Vector3Int s_Back; //Field offset: 0x54
	private int m_X; //Field offset: 0x0
	private int m_Y; //Field offset: 0x4
	private int m_Z; //Field offset: 0x8

	public static Vector3Int one
	{
		 get { } //Length: 76
	}

	public int x
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int y
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int z
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public static Vector3Int zero
	{
		 get { } //Length: 76
	}

	private static Vector3Int() { }

	public Vector3Int(int x, int y, int z) { }

	[IsReadOnly]
	public bool Equals(in Vector3Int other) { }

	[IsReadOnly]
	public bool Equals(Vector3Int other) { }

	[IsReadOnly]
	public override bool Equals(object other) { }

	public static Vector3Int get_one() { }

	[IsReadOnly]
	public int get_x() { }

	[IsReadOnly]
	public int get_y() { }

	[IsReadOnly]
	public int get_z() { }

	public static Vector3Int get_zero() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static Vector3Int Max(Vector3Int lhs, Vector3Int rhs) { }

	public static Vector3Int Min(Vector3Int lhs, Vector3Int rhs) { }

	public static Vector3Int op_Addition(Vector3Int a, Vector3Int b) { }

	public static Vector3Int op_Division(Vector3Int a, int b) { }

	public static bool op_Equality(Vector3Int lhs, Vector3Int rhs) { }

	public static Vector3 op_Implicit(Vector3Int v) { }

	public static Vector3Int op_Multiply(Vector3Int a, int b) { }

	public static Vector3Int op_Subtraction(Vector3Int a, Vector3Int b) { }

	public void set_x(int value) { }

	public void set_y(int value) { }

	public void set_z(int value) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

