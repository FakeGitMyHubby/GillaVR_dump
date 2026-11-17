namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct GeometryPoolDesc
{
	public int vertexPoolByteSize; //Field offset: 0x0
	public int indexPoolByteSize; //Field offset: 0x4
	public int meshChunkTablesByteSize; //Field offset: 0x8

	public static GeometryPoolDesc NewDefault() { }

}

