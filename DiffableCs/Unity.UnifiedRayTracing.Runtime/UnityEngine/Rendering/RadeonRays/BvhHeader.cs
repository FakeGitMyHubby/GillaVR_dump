namespace UnityEngine.Rendering.RadeonRays;

internal struct BvhHeader
{
	public uint internalNodeCount; //Field offset: 0x0
	public uint leafNodeCount; //Field offset: 0x4
	public uint root; //Field offset: 0x8
	public uint unused; //Field offset: 0xC
	public float3 globalAabbMin; //Field offset: 0x10
	public float3 globalAabbMax; //Field offset: 0x1C
	public uint3 unused3; //Field offset: 0x28
	public uint3 unused4; //Field offset: 0x34

}

