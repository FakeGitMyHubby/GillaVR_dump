namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct GPUDrivenSubMesh : AlignOfHelper<ValueTuple<byte, byte, byte, byte>>
{
	public MeshTopology topology; //Field offset: 0x0
	public uint baseVertex; //Field offset: 0x4
	public uint indexStart; //Field offset: 0x8
	public uint indexCount; //Field offset: 0xC

	public bool Equals(GPUDrivenSubMesh other) { }

}

