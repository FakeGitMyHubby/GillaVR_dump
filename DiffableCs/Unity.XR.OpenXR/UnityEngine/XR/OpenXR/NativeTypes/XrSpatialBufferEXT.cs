namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialBufferEXT : IComparable<FixedList512Bytes<T>>
{
	[CompilerGenerated]
	private readonly ulong <bufferId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly XrSpatialBufferTypeEXT <bufferType>k__BackingField; //Field offset: 0x8

	public ulong bufferId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialBufferTypeEXT bufferType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialBufferEXT(ulong bufferId, XrSpatialBufferTypeEXT bufferType) { }

	public bool Equals(XrSpatialBufferEXT other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public ulong get_bufferId() { }

	[CompilerGenerated]
	public XrSpatialBufferTypeEXT get_bufferType() { }

	public override int GetHashCode() { }

}

