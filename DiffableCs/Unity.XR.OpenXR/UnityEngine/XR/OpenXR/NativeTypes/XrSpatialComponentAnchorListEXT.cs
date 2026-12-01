namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentAnchorListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <locationCount>k__BackingField; //Field offset: 0x10
	private readonly XrPosef* <locations>k__BackingField; //Field offset: 0x18

	public uint locationCount
	{
		 get { } //Length: 8
	}

	public XrPosef* locations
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

	public XrSpatialComponentAnchorListEXT(void* next, uint locationCount, XrPosef* locations) { }

	public XrSpatialComponentAnchorListEXT(uint locationCount, XrPosef* locations) { }

	public XrSpatialComponentAnchorListEXT(void* next, NativeArray<XrPosef> locations) { }

	public XrSpatialComponentAnchorListEXT(NativeArray<XrPosef> locations) { }

	public XrSpatialComponentAnchorListEXT(void* next, ReadOnly<XrPosef> locations) { }

	public XrSpatialComponentAnchorListEXT(ReadOnly<XrPosef> locations) { }

	public uint get_locationCount() { }

	public XrPosef* get_locations() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

