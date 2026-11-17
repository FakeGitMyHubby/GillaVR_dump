namespace UnityEngine.UIElements.UIR;

[Flags]
internal enum RenderDataDirtyTypes : int
{
	None = null,
	Transform = null,
	ClipRectSize = null,
	Clipping = null,
	ClippingHierarchy = null,
	Visuals = null,
	VisualsHierarchy = null,
	VisualsOpacityId = null,
	Opacity = null,
	OpacityHierarchy = null,
	Color = null,
	AllVisuals = null,
}

