namespace UnityEngine.Rendering;

internal struct GPUComponentDesc
{
	public int propertyID; //Field offset: 0x0
	public int byteSize; //Field offset: 0x4
	public bool isPerInstance; //Field offset: 0x8
	public UnsafeList<GPUArchetypeHandle> archetypes; //Field offset: 0x10

}

