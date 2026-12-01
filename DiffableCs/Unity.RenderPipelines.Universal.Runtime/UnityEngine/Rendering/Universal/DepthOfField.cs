namespace UnityEngine.Rendering.Universal;

public sealed class DepthOfField : VolumeComponent, T
{
	public DepthOfFieldModeParameter mode; //Field offset: 0x38
	public MinFloatParameter gaussianStart; //Field offset: 0x40
	public MinFloatParameter gaussianEnd; //Field offset: 0x48
	public ClampedFloatParameter gaussianMaxRadius; //Field offset: 0x50
	public BoolParameter highQualitySampling; //Field offset: 0x58
	public MinFloatParameter focusDistance; //Field offset: 0x60
	public ClampedFloatParameter aperture; //Field offset: 0x68
	public ClampedFloatParameter focalLength; //Field offset: 0x70
	public ClampedIntParameter bladeCount; //Field offset: 0x78
	public ClampedFloatParameter bladeCurvature; //Field offset: 0x80
	public ClampedFloatParameter bladeRotation; //Field offset: 0x88

	public DepthOfField() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

