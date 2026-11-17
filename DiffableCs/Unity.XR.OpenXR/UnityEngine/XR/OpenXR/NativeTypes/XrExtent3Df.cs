namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrExtent3Df : IComparable<FixedList64Bytes<T>>
{
	[CompilerGenerated]
	private readonly float <width>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly float <height>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly float <depth>k__BackingField; //Field offset: 0x8

	public float depth
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float height
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float width
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrExtent3Df(float width, float height, float depth) { }

	public bool Equals(XrExtent3Df other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public float get_depth() { }

	[CompilerGenerated]
	public float get_height() { }

	[CompilerGenerated]
	public float get_width() { }

	public override int GetHashCode() { }

}

