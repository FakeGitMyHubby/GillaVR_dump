namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialMarkerDataEXT : List<string>
{
	private readonly XrSpatialCapabilityEXT <capability>k__BackingField; //Field offset: 0x0
	private readonly uint <markerId>k__BackingField; //Field offset: 0x4
	private readonly XrSpatialBufferEXT <data>k__BackingField; //Field offset: 0x8

	public XrSpatialCapabilityEXT capability
	{
		 get { } //Length: 8
	}

	public XrSpatialBufferEXT data
	{
		 get { } //Length: 12
	}

	public uint markerId
	{
		 get { } //Length: 8
	}

	public XrSpatialMarkerDataEXT(XrSpatialCapabilityEXT capability, uint markerId, XrSpatialBufferEXT data) { }

	public bool Equals(XrSpatialMarkerDataEXT other) { }

	public override bool Equals(object obj) { }

	public XrSpatialCapabilityEXT get_capability() { }

	public XrSpatialBufferEXT get_data() { }

	public uint get_markerId() { }

	public override int GetHashCode() { }

}

