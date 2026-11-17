namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeClass("Vector3f")]
[NativeHeader("Runtime/Math/Vector3.h")]
[NativeHeader("Runtime/Math/Vector3.h")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct Vector3 : T, Action<TElem, TElem, T1, T2, T3>
{
	private static readonly Vector3 zeroVector; //Field offset: 0x0
	private static readonly Vector3 oneVector; //Field offset: 0xC
	private static readonly Vector3 upVector; //Field offset: 0x18
	private static readonly Vector3 downVector; //Field offset: 0x24
	private static readonly Vector3 leftVector; //Field offset: 0x30
	private static readonly Vector3 rightVector; //Field offset: 0x3C
	private static readonly Vector3 forwardVector; //Field offset: 0x48
	private static readonly Vector3 backVector; //Field offset: 0x54
	private static readonly Vector3 positiveInfinityVector; //Field offset: 0x60
	private static readonly Vector3 negativeInfinityVector; //Field offset: 0x6C
	public float x; //Field offset: 0x0
	public float y; //Field offset: 0x4
	public float z; //Field offset: 0x8

	public static Vector3 back
	{
		 get { } //Length: 76
	}

	public static Vector3 down
	{
		 get { } //Length: 76
	}

	public static Vector3 forward
	{
		 get { } //Length: 76
	}

	public float Item
	{
		[IsReadOnly]
		 get { } //Length: 116
		 set { } //Length: 116
	}

	public static Vector3 left
	{
		 get { } //Length: 76
	}

	public float magnitude
	{
		[IsReadOnly]
		 get { } //Length: 120
	}

	public static Vector3 negativeInfinity
	{
		 get { } //Length: 76
	}

	public Vector3 normalized
	{
		[IsReadOnly]
		 get { } //Length: 220
	}

	public static Vector3 one
	{
		 get { } //Length: 76
	}

	public static Vector3 positiveInfinity
	{
		 get { } //Length: 76
	}

	public static Vector3 right
	{
		 get { } //Length: 76
	}

	public float sqrMagnitude
	{
		[IsReadOnly]
		 get { } //Length: 32
	}

	public static Vector3 up
	{
		 get { } //Length: 76
	}

	public static Vector3 zero
	{
		 get { } //Length: 76
	}

	private static Vector3() { }

	public Vector3(float x, float y) { }

	public Vector3(float x, float y, float z) { }

	public static float Angle(Vector3 from, Vector3 to) { }

	public static float Angle(in Vector3 from, in Vector3 to) { }

	public static Vector3 ClampMagnitude(Vector3 vector, float maxLength) { }

	public static Vector3 Cross(in Vector3 lhs, in Vector3 rhs) { }

	public static Vector3 Cross(Vector3 lhs, Vector3 rhs) { }

	public static float Distance(Vector3 a, Vector3 b) { }

	public static float Dot(Vector3 lhs, Vector3 rhs) { }

	public static float Dot(in Vector3 lhs, in Vector3 rhs) { }

	[IsReadOnly]
	public bool Equals(in Vector3 other) { }

	[IsReadOnly]
	public bool Equals(Vector3 other) { }

	[IsReadOnly]
	public override bool Equals(object other) { }

	public static Vector3 get_back() { }

	public static Vector3 get_down() { }

	public static Vector3 get_forward() { }

	[IsReadOnly]
	public float get_Item(int index) { }

	public static Vector3 get_left() { }

	[IsReadOnly]
	public float get_magnitude() { }

	public static Vector3 get_negativeInfinity() { }

	[IsReadOnly]
	public Vector3 get_normalized() { }

	public static Vector3 get_one() { }

	public static Vector3 get_positiveInfinity() { }

	public static Vector3 get_right() { }

	[IsReadOnly]
	public float get_sqrMagnitude() { }

	public static Vector3 get_up() { }

	public static Vector3 get_zero() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	[FreeFunction("VectorScripting::RotateTowards", IsThreadSafe = True)]
	private static Vector3 Internal_RotateTowards(in Vector3 current, in Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta) { }

	private static void Internal_RotateTowards_Injected(in Vector3 current, in Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta, out Vector3 ret) { }

	[FreeFunction("VectorScripting::Slerp", IsThreadSafe = True)]
	private static Vector3 Internal_Slerp(in Vector3 a, in Vector3 b, float t) { }

	private static void Internal_Slerp_Injected(in Vector3 a, in Vector3 b, float t, out Vector3 ret) { }

	public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { }

	public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t) { }

	public static float Magnitude(Vector3 vector) { }

	public static Vector3 Max(in Vector3 lhs, in Vector3 rhs) { }

	public static Vector3 Max(Vector3 lhs, Vector3 rhs) { }

	public static Vector3 Min(Vector3 lhs, Vector3 rhs) { }

	public static Vector3 Min(in Vector3 lhs, in Vector3 rhs) { }

	public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta) { }

	public static Vector3 Normalize(Vector3 value) { }

	public void Normalize() { }

	public static Vector3 Normalize(in Vector3 value) { }

	public static Vector3 op_Addition(Vector3 a, Vector3 b) { }

	public static Vector3 op_Division(Vector3 a, float d) { }

	public static bool op_Equality(Vector3 lhs, Vector3 rhs) { }

	public static float3 op_Implicit(Vector3 v) { }

	public static Vector3 op_Implicit(float3 v) { }

	public static bool op_Inequality(Vector3 lhs, Vector3 rhs) { }

	public static Vector3 op_Multiply(Vector3 a, float d) { }

	public static Vector3 op_Multiply(float d, Vector3 a) { }

	public static Vector3 op_Subtraction(Vector3 a, Vector3 b) { }

	public static Vector3 op_UnaryNegation(Vector3 a) { }

	public static void OrthoNormalize(ref Vector3 normal, ref Vector3 tangent) { }

	[FreeFunction("VectorScripting::OrthoNormalize", IsThreadSafe = True)]
	private static void OrthoNormalize2(ref Vector3 a, ref Vector3 b) { }

	public static Vector3 Project(Vector3 vector, Vector3 onNormal) { }

	public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal) { }

	public static Vector3 Reflect(Vector3 inDirection, Vector3 inNormal) { }

	public static Vector3 RotateTowards(Vector3 current, Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta) { }

	public static Vector3 Scale(Vector3 a, Vector3 b) { }

	public void Scale(Vector3 scale) { }

	public void set_Item(int index, float value) { }

	public static float SignedAngle(Vector3 from, Vector3 to, Vector3 axis) { }

	public static Vector3 Slerp(Vector3 a, Vector3 b, float t) { }

	[ExcludeFromDocs]
	public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime) { }

	public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { }

	public static Vector3 SmoothDamp(in Vector3 current, in Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { }

	public static float SqrMagnitude(Vector3 vector) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format) { }

	[IsReadOnly]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

