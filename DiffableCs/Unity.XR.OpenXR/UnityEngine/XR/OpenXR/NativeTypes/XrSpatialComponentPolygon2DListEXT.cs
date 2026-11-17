namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentPolygon2DListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <polygonCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialPolygon2DDataEXT* <polygons>k__BackingField; //Field offset: 0x18

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint polygonCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialPolygon2DDataEXT* polygons
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentPolygon2DListEXT(void* next, uint polygonCount, XrSpatialPolygon2DDataEXT* polygons) { }

	public XrSpatialComponentPolygon2DListEXT(uint polygonCount, XrSpatialPolygon2DDataEXT* polygons) { }

	public XrSpatialComponentPolygon2DListEXT(void* next, NativeArray<XrSpatialPolygon2DDataEXT> polygons) { }

	public XrSpatialComponentPolygon2DListEXT(NativeArray<XrSpatialPolygon2DDataEXT> polygons) { }

	public XrSpatialComponentPolygon2DListEXT(void* next, ReadOnly<XrSpatialPolygon2DDataEXT> polygons) { }

	public XrSpatialComponentPolygon2DListEXT(ReadOnly<XrSpatialPolygon2DDataEXT> polygons) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public uint get_polygonCount() { }

	[CompilerGenerated]
	public XrSpatialPolygon2DDataEXT* get_polygons() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

