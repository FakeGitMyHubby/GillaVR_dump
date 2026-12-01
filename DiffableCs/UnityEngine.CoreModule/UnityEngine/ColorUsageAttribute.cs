namespace UnityEngine;

public sealed class ColorUsageAttribute : PropertyAttribute
{
	public readonly bool showAlpha; //Field offset: 0x15
	public readonly bool hdr; //Field offset: 0x16
	public readonly float maxBrightness; //Field offset: 0x18
	public readonly float minExposureValue; //Field offset: 0x1C
	public readonly float maxExposureValue; //Field offset: 0x20

	public ColorUsageAttribute(bool showAlpha, bool hdr) { }

}

