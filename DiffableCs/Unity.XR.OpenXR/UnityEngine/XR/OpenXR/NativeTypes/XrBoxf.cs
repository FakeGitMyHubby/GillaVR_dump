namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrBoxf : T
{
	[CompilerGenerated]
	private readonly XrPosef <center>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly XrExtent3Df <extents>k__BackingField; //Field offset: 0x1C

	public XrPosef center
	{
		[CompilerGenerated]
		 get { } //Length: 20
	}

	public XrExtent3Df extents
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public XrBoxf(XrPosef center, XrExtent3Df extents) { }

	public bool Equals(XrBoxf other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public XrPosef get_center() { }

	[CompilerGenerated]
	public XrExtent3Df get_extents() { }

	public override int GetHashCode() { }

}

