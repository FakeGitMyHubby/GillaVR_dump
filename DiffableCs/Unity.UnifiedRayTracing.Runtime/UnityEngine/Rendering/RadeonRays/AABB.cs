namespace UnityEngine.Rendering.RadeonRays;

internal class AABB
{
	public float3 Min; //Field offset: 0x10
	public float3 Max; //Field offset: 0x1C

	public AABB() { }

	public AABB(float3 min, float3 max) { }

	public bool Contains(AABB rhs) { }

	public void Encapsulate(AABB aabb) { }

	public void Encapsulate(float3 point) { }

	public bool IsValid() { }

}

