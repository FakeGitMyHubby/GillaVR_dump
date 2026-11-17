namespace UnityEngine.Rendering.RadeonRays;

internal struct BvhNode
{
	public uint child0; //Field offset: 0x0
	public uint child1; //Field offset: 0x4
	public uint parent; //Field offset: 0x8
	public uint update; //Field offset: 0xC
	public float3 aabb0_min; //Field offset: 0x10
	public float3 aabb0_max; //Field offset: 0x1C
	public float3 aabb1_min; //Field offset: 0x28
	public float3 aabb1_max; //Field offset: 0x34

}

