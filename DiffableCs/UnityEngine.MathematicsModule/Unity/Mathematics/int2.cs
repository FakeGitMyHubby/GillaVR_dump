namespace Unity.Mathematics;

[DebuggerTypeProxy(typeof(DebuggerProxy))]
[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
public struct int2 : IEquatable<ReadOnlyMemory<T>>, T
{
	internal sealed class DebuggerProxy
	{

	}

	public int x; //Field offset: 0x0
	public int y; //Field offset: 0x4

	[EditorBrowsable(1)]
	public int4 xyxy
	{
		 get { } //Length: 12
	}

	public int2(int x, int y) { }

	public int2(int v) { }

	public bool Equals(int2 rhs) { }

	public override bool Equals(object o) { }

	public int4 get_xyxy() { }

	public override int GetHashCode() { }

	public static int2 op_Addition(int2 lhs, int2 rhs) { }

	public static int2 op_Addition(int2 lhs, int rhs) { }

	public static int2 op_BitwiseOr(int2 lhs, int2 rhs) { }

	public static int2 op_Division(int2 lhs, int rhs) { }

	public static int2 op_Implicit(int v) { }

	public static bool2 op_LessThan(int2 lhs, int2 rhs) { }

	public static int2 op_RightShift(int2 x, int n) { }

	public static int2 op_Subtraction(int2 lhs, int rhs) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

