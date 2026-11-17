namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct GeometryPoolEntryInfo
{
	public bool valid; //Field offset: 0x0
	public uint refCount; //Field offset: 0x4

	public static GeometryPoolEntryInfo NewDefault() { }

}

