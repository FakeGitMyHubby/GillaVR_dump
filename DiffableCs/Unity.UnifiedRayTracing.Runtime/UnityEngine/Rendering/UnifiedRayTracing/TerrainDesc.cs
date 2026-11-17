namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct TerrainDesc
{
	public Terrain terrain; //Field offset: 0x0
	public Matrix4x4 localToWorldMatrix; //Field offset: 0x8
	public uint mask; //Field offset: 0x48
	public uint renderingLayerMask; //Field offset: 0x4C
	public uint materialID; //Field offset: 0x50
	public bool enableTriangleCulling; //Field offset: 0x54
	public bool frontTriangleCounterClockwise; //Field offset: 0x55

	public TerrainDesc(Terrain terrain) { }

}

