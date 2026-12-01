namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialPolygon2DDataEXT : T
{
	private readonly XrPosef <origin>k__BackingField; //Field offset: 0x0
	private readonly XrSpatialBufferEXT <vertexBuffer>k__BackingField; //Field offset: 0x20

	public XrPosef origin
	{
		 get { } //Length: 20
	}

	public XrSpatialBufferEXT vertexBuffer
	{
		 get { } //Length: 12
	}

	public XrSpatialPolygon2DDataEXT(XrPosef origin, XrSpatialBufferEXT vertexBuffer) { }

	public bool Equals(XrSpatialPolygon2DDataEXT other) { }

	public override bool Equals(object obj) { }

	public XrPosef get_origin() { }

	public XrSpatialBufferEXT get_vertexBuffer() { }

	public override int GetHashCode() { }

}

