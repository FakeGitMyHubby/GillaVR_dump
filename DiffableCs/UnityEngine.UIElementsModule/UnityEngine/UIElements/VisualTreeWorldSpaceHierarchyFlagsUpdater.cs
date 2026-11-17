namespace UnityEngine.UIElements;

internal class VisualTreeWorldSpaceHierarchyFlagsUpdater : VisualTreeHierarchyFlagsUpdater
{

	public VisualTreeWorldSpaceHierarchyFlagsUpdater() { }

	private static void DirtyBoundingBoxHierarchy(VisualElement ve) { }

	private static void DirtyParentHierarchy(VisualElement ve, VisualElementTransformFlags flags) { }

	private static VisualElementTransformFlags GetParentMustDirtyFlags(VisualElement ve) { }

	public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	public override void Update() { }

}

