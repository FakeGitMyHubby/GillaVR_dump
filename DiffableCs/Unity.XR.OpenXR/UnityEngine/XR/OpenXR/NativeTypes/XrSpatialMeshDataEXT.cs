namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialMeshDataEXT : List<StatisticDefinition>
{
	private readonly XrPosef <origin>k__BackingField; //Field offset: 0x0
	private readonly XrSpatialBufferEXT <vertexBuffer>k__BackingField; //Field offset: 0x20
	private readonly XrSpatialBufferEXT <indexBuffer>k__BackingField; //Field offset: 0x30

	public XrSpatialBufferEXT indexBuffer
	{
		 get { } //Length: 12
	}

	public XrPosef origin
	{
		 get { } //Length: 20
	}

	public XrSpatialBufferEXT vertexBuffer
	{
		 get { } //Length: 12
	}

	public XrSpatialMeshDataEXT(XrPosef origin, XrSpatialBufferEXT vertexBuffer, XrSpatialBufferEXT indexBuffer) { }

	public bool Equals(XrSpatialMeshDataEXT other) { }

	public override bool Equals(object obj) { }

	public XrSpatialBufferEXT get_indexBuffer() { }

	public XrPosef get_origin() { }

	public XrSpatialBufferEXT get_vertexBuffer() { }

	public override int GetHashCode() { }

}

