namespace UnityEngine.Rendering;

[Flags]
public enum CullingOptions : int
{
	None = null,
	ForceEvenIfCameraIsNotActive = null,
	OcclusionCull = null,
	NeedsLighting = null,
	NeedsReflectionProbes = null,
	Stereo = null,
	DisablePerObjectCulling = null,
	ShadowCasters = null,
}

