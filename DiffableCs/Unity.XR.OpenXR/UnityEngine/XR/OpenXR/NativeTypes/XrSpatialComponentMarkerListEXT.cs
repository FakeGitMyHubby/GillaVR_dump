namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentMarkerListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <markerCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialMarkerDataEXT* <markers>k__BackingField; //Field offset: 0x18

	public uint markerCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialMarkerDataEXT* markers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentMarkerListEXT(void* next, uint markerCount, XrSpatialMarkerDataEXT* markers) { }

	public XrSpatialComponentMarkerListEXT(uint markerCount, XrSpatialMarkerDataEXT* markers) { }

	public XrSpatialComponentMarkerListEXT(void* next, NativeArray<XrSpatialMarkerDataEXT> markers) { }

	public XrSpatialComponentMarkerListEXT(NativeArray<XrSpatialMarkerDataEXT> markers) { }

	public XrSpatialComponentMarkerListEXT(void* next, ReadOnly<XrSpatialMarkerDataEXT> markers) { }

	public XrSpatialComponentMarkerListEXT(ReadOnly<XrSpatialMarkerDataEXT> markers) { }

	[CompilerGenerated]
	public uint get_markerCount() { }

	[CompilerGenerated]
	public XrSpatialMarkerDataEXT* get_markers() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

