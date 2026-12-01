namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialFilterTrackingStateEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly XrSpatialEntityTrackingStateEXT <trackingState>k__BackingField; //Field offset: 0x10

	public void* next
	{
		 get { } //Length: 8
	}

	public XrSpatialEntityTrackingStateEXT trackingState
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialFilterTrackingStateEXT(void* next, XrSpatialEntityTrackingStateEXT trackingState) { }

	public XrSpatialFilterTrackingStateEXT(XrSpatialEntityTrackingStateEXT trackingState) { }

	public void* get_next() { }

	public XrSpatialEntityTrackingStateEXT get_trackingState() { }

	public XrStructureType get_type() { }

}

