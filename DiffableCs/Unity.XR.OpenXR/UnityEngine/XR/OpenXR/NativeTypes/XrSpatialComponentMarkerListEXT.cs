namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentMarkerListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <markerCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialMarkerDataEXT* <markers>k__BackingField; //Field offset: 0x18

	public uint markerCount
	{
		 get { } //Length: 8
	}

	public XrSpatialMarkerDataEXT* markers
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

	public XrSpatialComponentMarkerListEXT(void* next, uint markerCount, XrSpatialMarkerDataEXT* markers) { }

	public XrSpatialComponentMarkerListEXT(uint markerCount, XrSpatialMarkerDataEXT* markers) { }

	public XrSpatialComponentMarkerListEXT(void* next, NativeArray<XrSpatialMarkerDataEXT> markers) { }

	public XrSpatialComponentMarkerListEXT(NativeArray<XrSpatialMarkerDataEXT> markers) { }

	public XrSpatialComponentMarkerListEXT(void* next, ReadOnly<XrSpatialMarkerDataEXT> markers) { }

	public XrSpatialComponentMarkerListEXT(ReadOnly<XrSpatialMarkerDataEXT> markers) { }

	public uint get_markerCount() { }

	public XrSpatialMarkerDataEXT* get_markers() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

