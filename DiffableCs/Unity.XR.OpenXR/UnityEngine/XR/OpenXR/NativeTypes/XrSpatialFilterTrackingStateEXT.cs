namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialFilterTrackingStateEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly XrSpatialEntityTrackingStateEXT <trackingState>k__BackingField; //Field offset: 0x10

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialEntityTrackingStateEXT trackingState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialFilterTrackingStateEXT(void* next, XrSpatialEntityTrackingStateEXT trackingState) { }

	public XrSpatialFilterTrackingStateEXT(XrSpatialEntityTrackingStateEXT trackingState) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrSpatialEntityTrackingStateEXT get_trackingState() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

