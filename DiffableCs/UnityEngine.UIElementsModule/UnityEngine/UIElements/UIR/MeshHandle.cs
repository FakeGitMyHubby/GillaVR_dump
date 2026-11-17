namespace UnityEngine.UIElements.UIR;

internal class MeshHandle
{
	internal Alloc allocVerts; //Field offset: 0x18
	internal Alloc allocIndices; //Field offset: 0x30
	internal Page allocPage; //Field offset: 0x48
	internal uint allocTime; //Field offset: 0x50
	internal uint updateAllocID; //Field offset: 0x54

	public MeshHandle() { }

}

