namespace UnityEngine.Rendering;

[Flags]
public enum PerObjectData : int
{
	None = null,
	LightProbe = null,
	ReflectionProbes = null,
	LightProbeProxyVolume = null,
	Lightmaps = null,
	LightData = null,
	MotionVectors = null,
	LightIndices = null,
	ReflectionProbeData = null,
	OcclusionProbe = null,
	OcclusionProbeProxyVolume = null,
	ShadowMask = null,
}

