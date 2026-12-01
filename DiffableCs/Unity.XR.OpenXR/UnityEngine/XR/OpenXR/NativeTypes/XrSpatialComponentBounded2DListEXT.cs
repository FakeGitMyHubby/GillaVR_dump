namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentBounded2DListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <boundCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialBounded2DDataEXT* <bounds>k__BackingField; //Field offset: 0x18

	public uint boundCount
	{
		 get { } //Length: 8
	}

	public XrSpatialBounded2DDataEXT* bounds
	{
		 get { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentBounded2DListEXT(void* next, uint boundCount, XrSpatialBounded2DDataEXT* bounds) { }

	public XrSpatialComponentBounded2DListEXT(uint boundCount, XrSpatialBounded2DDataEXT* bounds) { }

	public XrSpatialComponentBounded2DListEXT(void* next, NativeArray<XrSpatialBounded2DDataEXT> bounds) { }

	public XrSpatialComponentBounded2DListEXT(NativeArray<XrSpatialBounded2DDataEXT> bounds) { }

	public XrSpatialComponentBounded2DListEXT(void* next, ReadOnly<XrSpatialBounded2DDataEXT> bounds) { }

	public XrSpatialComponentBounded2DListEXT(ReadOnly<XrSpatialBounded2DDataEXT> bounds) { }

	public uint get_boundCount() { }

	public XrSpatialBounded2DDataEXT* get_bounds() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

