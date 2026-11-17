namespace UnityEngine.Rendering;

internal struct AABB
{
	public float3 center; //Field offset: 0x0
	public float3 extents; //Field offset: 0xC

	public float3 max
	{
		 get { } //Length: 32
	}

	public float3 min
	{
		 get { } //Length: 32
	}

	public float3 get_max() { }

	public float3 get_min() { }

	public override string ToString() { }

}

