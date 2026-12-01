namespace UnityEngine.Rendering;

internal struct GPUDrivenSubMesh : T
{
	public MeshTopology topology; //Field offset: 0x0
	public uint baseVertex; //Field offset: 0x4
	public uint indexStart; //Field offset: 0x8
	public uint indexCount; //Field offset: 0xC

	public bool Equals(GPUDrivenSubMesh other) { }

}

