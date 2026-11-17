namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = False)]
public sealed class ColorUsageAttribute : PropertyAttribute
{
	public readonly bool showAlpha; //Field offset: 0x15
	public readonly bool hdr; //Field offset: 0x16
	[Obsolete("This field is no longer used for anything.")]
	public readonly float maxBrightness; //Field offset: 0x18
	[Obsolete("This field is no longer used for anything.")]
	public readonly float minExposureValue; //Field offset: 0x1C
	[Obsolete("This field is no longer used for anything.")]
	public readonly float maxExposureValue; //Field offset: 0x20

	public ColorUsageAttribute(bool showAlpha, bool hdr) { }

}

