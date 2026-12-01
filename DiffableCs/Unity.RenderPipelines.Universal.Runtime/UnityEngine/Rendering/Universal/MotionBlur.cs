namespace UnityEngine.Rendering.Universal;

public sealed class MotionBlur : VolumeComponent, T
{
	public MotionBlurModeParameter mode; //Field offset: 0x38
	public MotionBlurQualityParameter quality; //Field offset: 0x40
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public ClampedFloatParameter clamp; //Field offset: 0x50

	public MotionBlur() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

