namespace UnityEngine.Rendering.Universal;

public sealed class LensDistortion : VolumeComponent, T
{
	public ClampedFloatParameter intensity; //Field offset: 0x38
	public ClampedFloatParameter xMultiplier; //Field offset: 0x40
	public ClampedFloatParameter yMultiplier; //Field offset: 0x48
	public Vector2Parameter center; //Field offset: 0x50
	public ClampedFloatParameter scale; //Field offset: 0x58

	public LensDistortion() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

