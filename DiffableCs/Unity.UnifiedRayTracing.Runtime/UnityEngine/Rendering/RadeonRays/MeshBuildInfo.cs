namespace UnityEngine.Rendering.RadeonRays;

internal struct MeshBuildInfo
{
	public GraphicsBuffer vertices; //Field offset: 0x0
	public int verticesStartOffset; //Field offset: 0x8
	public uint vertexCount; //Field offset: 0xC
	public uint vertexStride; //Field offset: 0x10
	public int baseVertex; //Field offset: 0x14
	public GraphicsBuffer triangleIndices; //Field offset: 0x18
	public int indicesStartOffset; //Field offset: 0x20
	public int baseIndex; //Field offset: 0x24
	public IndexFormat indexFormat; //Field offset: 0x28
	public uint triangleCount; //Field offset: 0x2C

}

