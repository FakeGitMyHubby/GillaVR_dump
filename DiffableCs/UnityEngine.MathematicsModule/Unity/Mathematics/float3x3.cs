namespace Unity.Mathematics;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
public struct float3x3 : IEquatable<U>, T
{
	public static readonly float3x3 identity; //Field offset: 0x0
	public float3 c0; //Field offset: 0x0
	public float3 c1; //Field offset: 0xC
	public float3 c2; //Field offset: 0x18

	public float3 Item
	{
		 get { } //Length: 12
	}

	private static float3x3() { }

	public float3x3(quaternion q) { }

	public float3x3(float4x4 f4x4) { }

	public float3x3(float3 c0, float3 c1, float3 c2) { }

	public float3x3(float m00, float m01, float m02, float m10, float m11, float m12, float m20, float m21, float m22) { }

	public bool Equals(float3x3 rhs) { }

	public override bool Equals(object o) { }

	public static float3x3 Euler(float3 xyz, RotationOrder order = null) { }

	public static float3x3 EulerXYZ(float3 xyz) { }

	public static float3x3 EulerXZY(float3 xyz) { }

	public static float3x3 EulerYXZ(float3 xyz) { }

	public static float3x3 EulerYZX(float3 xyz) { }

	public static float3x3 EulerZXY(float3 xyz) { }

	public static float3x3 EulerZYX(float3 xyz) { }

	public float3 get_Item(int index) { }

	public override int GetHashCode() { }

	public static float3x3 op_Explicit(float4x4 f4x4) { }

	public static float3x3 op_Multiply(float3x3 lhs, float rhs) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

