namespace UnityEngine.Rendering.Universal;

public sealed class ColorAdjustments : VolumeComponent, KeyValuePair<InternedString, __Canon>
{
	public FloatParameter postExposure; //Field offset: 0x38
	public ClampedFloatParameter contrast; //Field offset: 0x40
	public ColorParameter colorFilter; //Field offset: 0x48
	public ClampedFloatParameter hueShift; //Field offset: 0x50
	public ClampedFloatParameter saturation; //Field offset: 0x58

	public ColorAdjustments() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

