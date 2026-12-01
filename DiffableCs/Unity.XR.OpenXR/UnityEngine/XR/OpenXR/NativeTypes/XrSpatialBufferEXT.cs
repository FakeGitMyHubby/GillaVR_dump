namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialBufferEXT : T
{
	private readonly ulong <bufferId>k__BackingField; //Field offset: 0x0
	private readonly XrSpatialBufferTypeEXT <bufferType>k__BackingField; //Field offset: 0x8

	public ulong bufferId
	{
		 get { } //Length: 8
	}

	public XrSpatialBufferTypeEXT bufferType
	{
		 get { } //Length: 8
	}

	public XrSpatialBufferEXT(ulong bufferId, XrSpatialBufferTypeEXT bufferType) { }

	public bool Equals(XrSpatialBufferEXT other) { }

	public override bool Equals(object obj) { }

	public ulong get_bufferId() { }

	public XrSpatialBufferTypeEXT get_bufferType() { }

	public override int GetHashCode() { }

}

