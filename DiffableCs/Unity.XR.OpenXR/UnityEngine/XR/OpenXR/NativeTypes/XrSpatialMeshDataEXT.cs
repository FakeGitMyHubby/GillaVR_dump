namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialMeshDataEXT : T
{
	[CompilerGenerated]
	private readonly XrPosef <origin>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly XrSpatialBufferEXT <vertexBuffer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly XrSpatialBufferEXT <indexBuffer>k__BackingField; //Field offset: 0x30

	public XrSpatialBufferEXT indexBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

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

	public XrSpatialMeshDataEXT(XrPosef origin, XrSpatialBufferEXT vertexBuffer, XrSpatialBufferEXT indexBuffer) { }

	public bool Equals(XrSpatialMeshDataEXT other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public XrSpatialBufferEXT get_indexBuffer() { }

	[CompilerGenerated]
	public XrPosef get_origin() { }

	[CompilerGenerated]
	public XrSpatialBufferEXT get_vertexBuffer() { }

	public override int GetHashCode() { }

}

