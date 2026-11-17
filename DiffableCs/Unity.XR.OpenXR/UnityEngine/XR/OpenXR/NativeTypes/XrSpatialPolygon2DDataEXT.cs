namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialPolygon2DDataEXT : IComparable<FixedList64Bytes<T>>
{
	[CompilerGenerated]
	private readonly XrPosef <origin>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly XrSpatialBufferEXT <vertexBuffer>k__BackingField; //Field offset: 0x20

	public XrPosef origin
	{
		[CompilerGenerated]
		 get { } //Length: 20
	}

	public XrSpatialBufferEXT vertexBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public XrSpatialPolygon2DDataEXT(XrPosef origin, XrSpatialBufferEXT vertexBuffer) { }

	public bool Equals(XrSpatialPolygon2DDataEXT other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public XrPosef get_origin() { }

	[CompilerGenerated]
	public XrSpatialBufferEXT get_vertexBuffer() { }

	public override int GetHashCode() { }

}

