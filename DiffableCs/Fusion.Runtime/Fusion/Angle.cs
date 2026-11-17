namespace Fusion;

[NetworkStructWeaved(1)]
public struct Angle : Action<IsMemberResponse>, T
{
	private const int ACCURACY = null; //Field offset: 0x0
	private const int DECIMALS = null; //Field offset: 0x0
	private const int _360 = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF__VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__VALUE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	private int _value; //Field offset: 0x0

	public void Clamp(Angle min, Angle max) { }

	public static Angle Clamp(Angle value, Angle min, Angle max) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool Equals(Angle other) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static Angle Lerp(Angle a, Angle b, float t) { }

	public static Angle Max(Angle a, Angle b) { }

	public static Angle Min(Angle a, Angle b) { }

	public static Angle op_Addition(Angle a, Angle b) { }

	public static bool op_Equality(Angle a, Angle b) { }

	public static float op_Explicit(Angle value) { }

	public static double op_Explicit(Angle value) { }

	public static bool op_GreaterThan(Angle a, Angle b) { }

	public static bool op_GreaterThanOrEqual(Angle a, Angle b) { }

	public static Angle op_Implicit(double value) { }

	public static Angle op_Implicit(float value) { }

	public static Angle op_Implicit(int value) { }

	public static bool op_Inequality(Angle a, Angle b) { }

	public static bool op_LessThan(Angle a, Angle b) { }

	public static bool op_LessThanOrEqual(Angle a, Angle b) { }

	public static Angle op_Subtraction(Angle a, Angle b) { }

	[IsReadOnly]
	public override string ToString() { }

}

