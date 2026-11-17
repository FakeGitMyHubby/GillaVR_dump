namespace UnityEngine.UIElements;

internal class VisualTreeHierarchyFlagsUpdater : BaseVisualTreeUpdater
{
	private static readonly string s_Description; //Field offset: 0x0
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x8
	private uint m_Version; //Field offset: 0x28
	private uint m_LastVersion; //Field offset: 0x2C

	public override ProfilerMarker profilerMarker
	{
		 get { } //Length: 88
	}

	private static VisualTreeHierarchyFlagsUpdater() { }

	public VisualTreeHierarchyFlagsUpdater() { }

	private static void DirtyBoundingBoxHierarchy(VisualElement ve) { }

	protected static void DirtyChildrenHierarchy(VisualElement ve, ValueTuple<VisualElementFlags, VisualElementTransformFlags> mustDirty) { }

	private static void DirtyParentHierarchy(VisualElement ve, VisualElementTransformFlags flags) { }

	public override ProfilerMarker get_profilerMarker() { }

	protected static ValueTuple<VisualElementFlags, VisualElementTransformFlags> GetChildrenMustDirtyFlags(VisualElement ve, VersionChangeType versionChangeType) { }

	public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	public override void Update() { }

}

