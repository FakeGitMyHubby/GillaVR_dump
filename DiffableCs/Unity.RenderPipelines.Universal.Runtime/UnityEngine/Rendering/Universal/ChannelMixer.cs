namespace UnityEngine.Rendering.Universal;

public sealed class ChannelMixer : VolumeComponent, KeyValuePair<InternedString, object>
{
	public ClampedFloatParameter redOutRedIn; //Field offset: 0x38
	public ClampedFloatParameter redOutGreenIn; //Field offset: 0x40
	public ClampedFloatParameter redOutBlueIn; //Field offset: 0x48
	public ClampedFloatParameter greenOutRedIn; //Field offset: 0x50
	public ClampedFloatParameter greenOutGreenIn; //Field offset: 0x58
	public ClampedFloatParameter greenOutBlueIn; //Field offset: 0x60
	public ClampedFloatParameter blueOutRedIn; //Field offset: 0x68
	public ClampedFloatParameter blueOutGreenIn; //Field offset: 0x70
	public ClampedFloatParameter blueOutBlueIn; //Field offset: 0x78

	public ChannelMixer() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

