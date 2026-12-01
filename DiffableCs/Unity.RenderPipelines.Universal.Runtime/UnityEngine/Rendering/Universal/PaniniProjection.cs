namespace UnityEngine.Rendering.Universal;

public sealed class PaniniProjection : VolumeComponent, KeyValuePair<NetworkId, int>
{
	public ClampedFloatParameter distance; //Field offset: 0x38
	public ClampedFloatParameter cropToFit; //Field offset: 0x40

	public PaniniProjection() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

