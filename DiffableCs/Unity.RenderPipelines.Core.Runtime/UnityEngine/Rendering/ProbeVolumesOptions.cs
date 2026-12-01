namespace UnityEngine.Rendering;

public sealed class ProbeVolumesOptions : VolumeComponent
{
	public ClampedFloatParameter normalBias; //Field offset: 0x38
	public ClampedFloatParameter viewBias; //Field offset: 0x40
	public BoolParameter scaleBiasWithMinProbeDistance; //Field offset: 0x48
	public ClampedFloatParameter samplingNoise; //Field offset: 0x50
	public BoolParameter animateSamplingNoise; //Field offset: 0x58
	public APVLeakReductionModeParameter leakReductionMode; //Field offset: 0x60
	public ClampedFloatParameter minValidDotProductValue; //Field offset: 0x68
	public BoolParameter occlusionOnlyReflectionNormalization; //Field offset: 0x70
	public ClampedFloatParameter intensityMultiplier; //Field offset: 0x78
	public ClampedFloatParameter skyOcclusionIntensityMultiplier; //Field offset: 0x80
	public Vector3Parameter worldOffset; //Field offset: 0x88

	public ProbeVolumesOptions() { }

}

