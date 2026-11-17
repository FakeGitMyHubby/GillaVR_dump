namespace UnityEngine.Rendering.RadeonRays;

internal struct Transform
{
	public float4 row0; //Field offset: 0x0
	public float4 row1; //Field offset: 0x10
	public float4 row2; //Field offset: 0x20

	public Transform(float4 row0, float4 row1, float4 row2) { }

	public static Transform Identity() { }

	public Transform Inverse() { }

	public static Transform Scale(float3 scale) { }

	public static Transform Translation(float3 translation) { }

	public static Transform TRS(float3 translation, float3 rotation, float3 scale) { }

}

