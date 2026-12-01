namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrExtent3Df : T
{
	private readonly float <width>k__BackingField; //Field offset: 0x0
	private readonly float <height>k__BackingField; //Field offset: 0x4
	private readonly float <depth>k__BackingField; //Field offset: 0x8

	public float depth
	{
		 get { } //Length: 8
	}

	public float height
	{
		 get { } //Length: 8
	}

	public float width
	{
		 get { } //Length: 8
	}

	public XrExtent3Df(float width, float height, float depth) { }

	public bool Equals(XrExtent3Df other) { }

	public override bool Equals(object obj) { }

	public float get_depth() { }

	public float get_height() { }

	public float get_width() { }

	public override int GetHashCode() { }

}

