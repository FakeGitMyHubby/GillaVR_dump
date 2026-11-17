namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct VertexBufferChunk
{
	public GraphicsBuffer vertices; //Field offset: 0x0
	public int verticesStartOffset; //Field offset: 0x8
	public uint vertexCount; //Field offset: 0xC
	public uint vertexStride; //Field offset: 0x10
	public int baseVertex; //Field offset: 0x14

}

