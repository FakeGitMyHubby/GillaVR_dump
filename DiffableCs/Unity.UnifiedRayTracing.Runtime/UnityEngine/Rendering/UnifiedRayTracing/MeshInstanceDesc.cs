namespace UnityEngine.Rendering.UnifiedRayTracing;

public struct MeshInstanceDesc
{
	public Mesh mesh; //Field offset: 0x0
	public int subMeshIndex; //Field offset: 0x8
	public Matrix4x4 localToWorldMatrix; //Field offset: 0xC
	public uint mask; //Field offset: 0x4C
	public uint instanceID; //Field offset: 0x50
	public bool enableTriangleCulling; //Field offset: 0x54
	public bool frontTriangleCounterClockwise; //Field offset: 0x55
	public bool opaqueGeometry; //Field offset: 0x56

	public MeshInstanceDesc(Mesh mesh, int subMeshIndex = null) { }

}

