namespace UnityEngine.UIElements;

internal delegate HierarchyEvent
{

	public HierarchyEvent(object object, nint method) { }

	public virtual void Invoke(VisualElement ve, HierarchyChangeType changeType, IReadOnlyList<VisualElement> additionalContext = null) { }

}

