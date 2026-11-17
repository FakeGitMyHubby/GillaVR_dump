namespace UnityEngine.UIElements;

[Flags]
internal enum VisualElementTransformFlags : int
{
	WorldTransformDirty = null,
	WorldTransformInverseDirty = null,
	BoundingBoxDirty = null,
	WorldBoundingBoxDirty = null,
	BoundingBoxWithoutNestedDirty = null,
	Needs3DBounds = null,
	LocalBounds3DDirty = null,
	LocalBoundsWithoutNested3DDirty = null,
	BoundingBoxDirtiedSinceLastLayoutPass = null,
	DisableClipping = null,
	HierarchyDisplayed = null,
	LayoutManual = null,
	PickingIgnore = null,
	UsesContainsPoint = null,
	Init = null,
}

