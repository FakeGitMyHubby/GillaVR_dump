namespace UnityEngine.Rendering;

[Flags]
public enum SortingCriteria : int
{
	None = null,
	SortingLayer = null,
	RenderQueue = null,
	BackToFront = null,
	QuantizedFrontToBack = null,
	OptimizeStateChanges = null,
	CanvasOrder = null,
	RendererPriority = null,
	CommonOpaque = null,
	CommonTransparent = null,
}

