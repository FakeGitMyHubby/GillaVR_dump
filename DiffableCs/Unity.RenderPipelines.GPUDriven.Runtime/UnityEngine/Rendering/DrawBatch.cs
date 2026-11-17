namespace UnityEngine.Rendering;

internal struct DrawBatch
{
	public DrawKey key; //Field offset: 0x0
	public int instanceCount; //Field offset: 0x40
	public int instanceOffset; //Field offset: 0x44
	public MeshTopology topology; //Field offset: 0x48
	public uint baseVertex; //Field offset: 0x4C
	public uint firstIndex; //Field offset: 0x50
	public uint indexCount; //Field offset: 0x54

}

