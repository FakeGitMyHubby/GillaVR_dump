namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialBounded2DDataEXT : T
{
	private readonly XrPosef <center>k__BackingField; //Field offset: 0x0
	private readonly XrExtent2Df <extents>k__BackingField; //Field offset: 0x1C

	public XrPosef center
	{
		 get { } //Length: 20
	}

	public XrExtent2Df extents
	{
		 get { } //Length: 8
	}

	public XrSpatialBounded2DDataEXT(XrPosef center, XrExtent2Df extents) { }

	public bool Equals(XrSpatialBounded2DDataEXT other) { }

	public override bool Equals(object obj) { }

	public XrPosef get_center() { }

	public XrExtent2Df get_extents() { }

	public override int GetHashCode() { }

}

