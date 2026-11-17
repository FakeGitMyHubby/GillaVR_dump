namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialBounded2DDataEXT : IComparable<FixedList512Bytes<T>>
{
	[CompilerGenerated]
	private readonly XrPosef <center>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly XrExtent2Df <extents>k__BackingField; //Field offset: 0x1C

	public XrPosef center
	{
		[CompilerGenerated]
		 get { } //Length: 20
	}

	public XrExtent2Df extents
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialBounded2DDataEXT(XrPosef center, XrExtent2Df extents) { }

	public bool Equals(XrSpatialBounded2DDataEXT other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public XrPosef get_center() { }

	[CompilerGenerated]
	public XrExtent2Df get_extents() { }

	public override int GetHashCode() { }

}

