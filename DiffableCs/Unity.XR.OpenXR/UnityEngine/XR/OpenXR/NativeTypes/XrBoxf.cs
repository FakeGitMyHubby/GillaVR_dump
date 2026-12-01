namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrBoxf : List<string>
{
	private readonly XrPosef <center>k__BackingField; //Field offset: 0x0
	private readonly XrExtent3Df <extents>k__BackingField; //Field offset: 0x1C

	public XrPosef center
	{
		 get { } //Length: 20
	}

	public XrExtent3Df extents
	{
		 get { } //Length: 12
	}

	public XrBoxf(XrPosef center, XrExtent3Df extents) { }

	public bool Equals(XrBoxf other) { }

	public override bool Equals(object obj) { }

	public XrPosef get_center() { }

	public XrExtent3Df get_extents() { }

	public override int GetHashCode() { }

}

