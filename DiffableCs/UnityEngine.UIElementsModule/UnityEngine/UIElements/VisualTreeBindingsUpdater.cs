namespace UnityEngine.UIElements;

internal class VisualTreeBindingsUpdater : BaseVisualTreeHierarchyTrackerUpdater
{
	private static readonly PropertyName s_BindingRequestObjectVEPropertyName; //Field offset: 0x0
	private static readonly PropertyName s_AdditionalBindingObjectVEPropertyName; //Field offset: 0x4
	private static readonly string s_Description; //Field offset: 0x8
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x10
	private static readonly ProfilerMarker s_ProfilerBindingRequestsMarker; //Field offset: 0x18
	private static ProfilerMarker s_MarkerUpdate; //Field offset: 0x20
	private static ProfilerMarker s_MarkerPoll; //Field offset: 0x28
	[CompilerGenerated]
	private static bool <disableBindingsThrottling>k__BackingField; //Field offset: 0x30
	private readonly HashSet<VisualElement> m_ElementsWithBindings; //Field offset: 0x40
	private readonly HashSet<VisualElement> m_ElementsToAdd; //Field offset: 0x48
	private readonly HashSet<VisualElement> m_ElementsToRemove; //Field offset: 0x50
	private long m_LastUpdateTime; //Field offset: 0x58
	private HashSet<VisualElement> m_ElementsToBind; //Field offset: 0x60
	[CompilerGenerated]
	private Dictionary<object, object> <temporaryObjectCache>k__BackingField; //Field offset: 0x68
	private List<IBinding> updatedBindings; //Field offset: 0x70

	public static bool disableBindingsThrottling
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public override ProfilerMarker profilerMarker
	{
		 get { } //Length: 88
	}

	public Dictionary<object, object> temporaryObjectCache
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static VisualTreeBindingsUpdater() { }

	public VisualTreeBindingsUpdater() { }

	private long CurrentTime() { }

	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	public static bool get_disableBindingsThrottling() { }

	public override ProfilerMarker get_profilerMarker() { }

	[CompilerGenerated]
	public Dictionary<object, object> get_temporaryObjectCache() { }

	public static IBinding GetAdditionalBinding(VisualElement ve) { }

	private IBinding GetBindingObjectFromElement(VisualElement ve) { }

	protected override void OnHierarchyChange(VisualElement ve, HierarchyChangeType type) { }

	public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	public void PerformTrackingOperations() { }

	public bool ShouldProcessBindings(long startTime) { }

	private void StartTracking(VisualElement ve) { }

	private void StartTrackingRecursive(VisualElement ve) { }

	private void StopTracking(VisualElement ve) { }

	private void StopTrackingRecursive(VisualElement ve) { }

	public override void Update() { }

	private void UpdateBindings() { }

}

