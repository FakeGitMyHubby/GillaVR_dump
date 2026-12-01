namespace UnityEngine.Rendering.Universal;

public sealed class SplitToning : VolumeComponent, T
{
	public ColorParameter shadows; //Field offset: 0x38
	public ColorParameter highlights; //Field offset: 0x40
	public ClampedFloatParameter balance; //Field offset: 0x48

	public SplitToning() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

