namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialMarkerDataEXT : T
{
	[CompilerGenerated]
	private readonly XrSpatialCapabilityEXT <capability>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly uint <markerId>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly XrSpatialBufferEXT <data>k__BackingField; //Field offset: 0x8

	public XrSpatialCapabilityEXT capability
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialBufferEXT data
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public uint markerId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialMarkerDataEXT(XrSpatialCapabilityEXT capability, uint markerId, XrSpatialBufferEXT data) { }

	public bool Equals(XrSpatialMarkerDataEXT other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public XrSpatialCapabilityEXT get_capability() { }

	[CompilerGenerated]
	public XrSpatialBufferEXT get_data() { }

	[CompilerGenerated]
	public uint get_markerId() { }

	public override int GetHashCode() { }

}

