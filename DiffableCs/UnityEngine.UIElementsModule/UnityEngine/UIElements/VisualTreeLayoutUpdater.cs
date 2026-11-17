namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class VisualTreeLayoutUpdater : BaseVisualTreeUpdater
{
	private static readonly string s_Description; //Field offset: 0x0
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x8
	private static readonly ProfilerMarker k_ComputeLayoutMarker; //Field offset: 0x10
	private static readonly ProfilerMarker k_UpdateSubTreeMarker; //Field offset: 0x18
	private static readonly ProfilerMarker k_DispatchChangeEventsMarker; //Field offset: 0x20
	private List<ValueTuple<Rect, Rect, VisualElement>> changeEventsList; //Field offset: 0x28
	private List<VisualElement> missedHierarchyChangeEventsList; //Field offset: 0x30
	private TextJobSystem m_TextJobSystem; //Field offset: 0x38

	public override ProfilerMarker profilerMarker
	{
		 get { } //Length: 88
	}

	private static VisualTreeLayoutUpdater() { }

	public VisualTreeLayoutUpdater() { }

	private void DispatchChangeEvents(List<ValueTuple<Rect, Rect, VisualElement>> changeEvents, int currentLayoutPass) { }

	private void DispatchMissedHierarchyChangeEvents(List<VisualElement> missedHierarchyChangeEvents, int currentLayoutPass) { }

	public override ProfilerMarker get_profilerMarker() { }

	public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	public override void Update() { }

	private static bool UpdateHierarchyDisplayed(VisualElement ve, List<ValueTuple<Rect, Rect, VisualElement>> changeEvents, bool inheritedDisplayed = null) { }

	private void UpdateSubTree(VisualElement ve, List<ValueTuple<Rect, Rect, VisualElement>> changeEvents) { }

}

