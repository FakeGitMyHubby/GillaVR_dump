namespace UnityEngine.UIElements;

internal class VisualElementAnimationSystem : BaseVisualTreeUpdater
{
	private static readonly string s_Description; //Field offset: 0x0
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x8
	private static readonly string s_StylePropertyAnimationDescription; //Field offset: 0x10
	private static readonly ProfilerMarker s_StylePropertyAnimationProfilerMarker; //Field offset: 0x18
	private HashSet<IValueAnimationUpdate> m_Animations; //Field offset: 0x28
	private List<IValueAnimationUpdate> m_IterationList; //Field offset: 0x30
	private bool m_HasNewAnimations; //Field offset: 0x38
	private bool m_IterationListDirty; //Field offset: 0x39
	private double lastUpdate; //Field offset: 0x40

	public override ProfilerMarker profilerMarker
	{
		 get { } //Length: 88
	}

	private static ProfilerMarker stylePropertyAnimationProfilerMarker
	{
		 get { } //Length: 88
	}

	private static VisualElementAnimationSystem() { }

	public VisualElementAnimationSystem() { }

	public override ProfilerMarker get_profilerMarker() { }

	private static ProfilerMarker get_stylePropertyAnimationProfilerMarker() { }

	public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	public void RegisterAnimation(IValueAnimationUpdate anim) { }

	public void RegisterAnimations(List<IValueAnimationUpdate> anims) { }

	public void UnregisterAnimation(IValueAnimationUpdate anim) { }

	public void UnregisterAnimations(List<IValueAnimationUpdate> anims) { }

	public override void Update() { }

}

