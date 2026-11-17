namespace UnityEngine.Rendering;

[Flags]
public enum SubPassFlags : int
{
	None = null,
	ReadOnlyDepth = null,
	ReadOnlyStencil = null,
	ReadOnlyDepthStencil = null,
	UseShadingRateImage = null,
	TileProperties = null,
	MultiviewRenderRegionsCompatible = null,
}

