namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentPolygon2DListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <polygonCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialPolygon2DDataEXT* <polygons>k__BackingField; //Field offset: 0x18

	public void* next
	{
		 get { } //Length: 8
	}

	public uint polygonCount
	{
		 get { } //Length: 8
	}

	public XrSpatialPolygon2DDataEXT* polygons
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentPolygon2DListEXT(void* next, uint polygonCount, XrSpatialPolygon2DDataEXT* polygons) { }

	public XrSpatialComponentPolygon2DListEXT(uint polygonCount, XrSpatialPolygon2DDataEXT* polygons) { }

	public XrSpatialComponentPolygon2DListEXT(void* next, NativeArray<XrSpatialPolygon2DDataEXT> polygons) { }

	public XrSpatialComponentPolygon2DListEXT(NativeArray<XrSpatialPolygon2DDataEXT> polygons) { }

	public XrSpatialComponentPolygon2DListEXT(void* next, ReadOnly<XrSpatialPolygon2DDataEXT> polygons) { }

	public XrSpatialComponentPolygon2DListEXT(ReadOnly<XrSpatialPolygon2DDataEXT> polygons) { }

	public void* get_next() { }

	public uint get_polygonCount() { }

	public XrSpatialPolygon2DDataEXT* get_polygons() { }

	public XrStructureType get_type() { }

}

