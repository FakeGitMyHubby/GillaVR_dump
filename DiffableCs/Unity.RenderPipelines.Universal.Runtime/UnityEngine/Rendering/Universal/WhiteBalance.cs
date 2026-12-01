namespace UnityEngine.Rendering.Universal;

public sealed class WhiteBalance : VolumeComponent, KeyValuePair<NetworkId, __Canon>
{
	public ClampedFloatParameter temperature; //Field offset: 0x38
	public ClampedFloatParameter tint; //Field offset: 0x40

	public WhiteBalance() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

