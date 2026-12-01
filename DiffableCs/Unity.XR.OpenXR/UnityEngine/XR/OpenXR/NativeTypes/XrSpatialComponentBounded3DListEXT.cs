namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentBounded3DListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <boundCount>k__BackingField; //Field offset: 0x10
	private readonly XrBoxf* <bounds>k__BackingField; //Field offset: 0x18

	public uint boundCount
	{
		 get { } //Length: 8
	}

	public XrBoxf* bounds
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

	public XrSpatialComponentBounded3DListEXT(void* next, uint boundCount, XrBoxf* bounds) { }

	public XrSpatialComponentBounded3DListEXT(uint boundCount, XrBoxf* bounds) { }

	public XrSpatialComponentBounded3DListEXT(void* next, NativeArray<XrBoxf> bounds) { }

	public XrSpatialComponentBounded3DListEXT(NativeArray<XrBoxf> bounds) { }

	public XrSpatialComponentBounded3DListEXT(void* next, ReadOnly<XrBoxf> bounds) { }

	public XrSpatialComponentBounded3DListEXT(ReadOnly<XrBoxf> bounds) { }

	public uint get_boundCount() { }

	public XrBoxf* get_bounds() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

