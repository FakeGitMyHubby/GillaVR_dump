namespace UnityEngine.Rendering.Universal;

public sealed class Vignette : VolumeComponent, T
{
	public ColorParameter color; //Field offset: 0x38
	public Vector2Parameter center; //Field offset: 0x40
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public ClampedFloatParameter smoothness; //Field offset: 0x50
	public BoolParameter rounded; //Field offset: 0x58

	public Vignette() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

