namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeHeader("Runtime/Math/Quaternion.h")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[UsedByNativeCode]
public struct Quaternion : T, Action<InputControl, double, long, int>
{
	private static readonly Quaternion identityQuaternion; //Field offset: 0x0
	public float x; //Field offset: 0x0
	public float y; //Field offset: 0x4
	public float z; //Field offset: 0x8
	public float w; //Field offset: 0xC

	public Vector3 eulerAngles
	{
		[IsReadOnly]
		 get { } //Length: 36
	}

	public static Quaternion identity
	{
		 get { } //Length: 76
	}

	public Quaternion normalized
	{
		[IsReadOnly]
		 get { } //Length: 200
	}

	private static Quaternion() { }

	public Quaternion(float x, float y, float z, float w) { }

	public static float Angle(Quaternion a, Quaternion b) { }

	public static float Angle(in Quaternion a, in Quaternion b) { }

	public static Quaternion AngleAxis(float angle, Vector3 axis) { }

	public static float Dot(Quaternion a, Quaternion b) { }

	public static float Dot(in Quaternion a, in Quaternion b) { }

	[IsReadOnly]
	public bool Equals(in Quaternion other) { }

	[IsReadOnly]
	public bool Equals(Quaternion other) { }

	[IsReadOnly]
	public override bool Equals(object other) { }

	public static Quaternion Euler(float x, float y, float z) { }

	public static Quaternion Euler(Vector3 euler) { }

	public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection) { }

	[IsReadOnly]
	public Vector3 get_eulerAngles() { }

	public static Quaternion get_identity() { }

	[IsReadOnly]
	public Quaternion get_normalized() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	[FreeFunction("QuaternionScripting::AngleAxis", IsThreadSafe = True)]
	private static Quaternion Internal_AngleAxis(float angle, in Vector3 axis) { }

	private static void Internal_AngleAxis_Injected(float angle, in Vector3 axis, out Quaternion ret) { }

	[FreeFunction("EulerToQuaternion", IsThreadSafe = True)]
	private static Quaternion Internal_FromEulerRad(in Vector3 euler) { }

	private static void Internal_FromEulerRad_Injected(in Vector3 euler, out Quaternion ret) { }

	[FreeFunction("FromToQuaternionSafe", IsThreadSafe = True)]
	private static Quaternion Internal_FromToRotation(in Vector3 fromDirection, in Vector3 toDirection) { }

	private static void Internal_FromToRotation_Injected(in Vector3 fromDirection, in Vector3 toDirection, out Quaternion ret) { }

	[FreeFunction("QuaternionScripting::Inverse", IsThreadSafe = True)]
	private static Quaternion Internal_Inverse(in Quaternion rotation) { }

	private static void Internal_Inverse_Injected(in Quaternion rotation, out Quaternion ret) { }

	[FreeFunction("QuaternionScripting::Lerp", IsThreadSafe = True)]
	private static Quaternion Internal_Lerp(in Quaternion a, in Quaternion b, float t) { }

	private static void Internal_Lerp_Injected(in Quaternion a, in Quaternion b, float t, out Quaternion ret) { }

	[FreeFunction("QuaternionScripting::LookRotation", IsThreadSafe = True)]
	private static Quaternion Internal_LookRotation(in Vector3 forward, in Vector3 upwards) { }

	private static void Internal_LookRotation_Injected(in Vector3 forward, in Vector3 upwards, out Quaternion ret) { }

	private static Vector3 Internal_MakePositive(Vector3 euler) { }

	[FreeFunction("QuaternionScripting::Slerp", IsThreadSafe = True)]
	private static Quaternion Internal_Slerp(in Quaternion a, in Quaternion b, float t) { }

	private static void Internal_Slerp_Injected(in Quaternion a, in Quaternion b, float t, out Quaternion ret) { }

	[FreeFunction("QuaternionScripting::SlerpUnclamped", IsThreadSafe = True)]
	private static Quaternion Internal_SlerpUnclamped(in Quaternion a, in Quaternion b, float t) { }

	private static void Internal_SlerpUnclamped_Injected(in Quaternion a, in Quaternion b, float t, out Quaternion ret) { }

	[FreeFunction("QuaternionScripting::ToAxisAngle", IsThreadSafe = True)]
	private static void Internal_ToAxisAngleRad(in Quaternion q, out Vector3 axis, out float angle) { }

	[FreeFunction("QuaternionScripting::ToEuler", IsThreadSafe = True)]
	private static Vector3 Internal_ToEulerRad(in Quaternion rotation) { }

	private static void Internal_ToEulerRad_Injected(in Quaternion rotation, out Vector3 ret) { }

	public static Quaternion Inverse(Quaternion rotation) { }

	private static bool IsEqualUsingDot(float dot) { }

	public static Quaternion Lerp(Quaternion a, Quaternion b, float t) { }

	[ExcludeFromDocs]
	public static Quaternion LookRotation(Vector3 forward) { }

	public static Quaternion LookRotation(Vector3 forward, Vector3 upwards) { }

	public static Quaternion Normalize(in Quaternion q) { }

	public static Quaternion Normalize(Quaternion q) { }

	public static bool op_Equality(Quaternion lhs, Quaternion rhs) { }

	public static quaternion op_Implicit(Quaternion q) { }

	public static bool op_Inequality(Quaternion lhs, Quaternion rhs) { }

	public static Vector3 op_Multiply(Quaternion rotation, Vector3 point) { }

	public static Quaternion op_Multiply(Quaternion lhs, Quaternion rhs) { }

	public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta) { }

	public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { }

	public static Quaternion SlerpUnclamped(Quaternion a, Quaternion b, float t) { }

	public static Quaternion SlerpUnclamped(in Quaternion a, in Quaternion b, float t) { }

	public void ToAngleAxis(out float angle, out Vector3 axis) { }

	[IsReadOnly]
	public string ToString(string format) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

