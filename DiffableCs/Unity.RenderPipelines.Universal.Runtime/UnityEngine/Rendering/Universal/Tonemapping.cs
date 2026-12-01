namespace UnityEngine.Rendering.Universal;

public sealed class Tonemapping : VolumeComponent, KeyValuePair<NetworkId, NetworkObjectMeta>
{
	public TonemappingModeParameter mode; //Field offset: 0x38
	public NeutralRangeReductionModeParameter neutralHDRRangeReductionMode; //Field offset: 0x40
	public HDRACESPresetParameter acesPreset; //Field offset: 0x48
	public ClampedFloatParameter hueShiftAmount; //Field offset: 0x50
	public BoolParameter detectPaperWhite; //Field offset: 0x58
	public ClampedFloatParameter paperWhite; //Field offset: 0x60
	public BoolParameter detectBrightnessLimits; //Field offset: 0x68
	public ClampedFloatParameter minNits; //Field offset: 0x70
	public ClampedFloatParameter maxNits; //Field offset: 0x78

	public Tonemapping() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

