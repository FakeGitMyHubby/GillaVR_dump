namespace UnityEngine.Rendering;

[Flags]
public enum FoveatedRenderingCaps : int
{
	None = null,
	FoveationImage = null,
	NonUniformRaster = null,
	ModeChangeOnlyBeforeRenderTargetSet = null,
}

