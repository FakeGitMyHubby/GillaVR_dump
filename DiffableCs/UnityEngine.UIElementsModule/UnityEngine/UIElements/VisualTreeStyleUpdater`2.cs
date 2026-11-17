namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class VisualTreeStyleUpdater`2 : BaseVisualTreeUpdater
{
	private static readonly string s_Description; //Field offset: 0x0
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x0
	private HashSet<VisualElement> m_ApplyStyleUpdateList; //Field offset: 0x0
	private HashSet<VisualElement> m_TransitionPropertyUpdateList; //Field offset: 0x0
	private bool m_IsApplyingStyles; //Field offset: 0x0
	private uint m_Version; //Field offset: 0x0
	private uint m_LastVersion; //Field offset: 0x0
	private TTraversal m_StyleContextHierarchyTraversal; //Field offset: 0x0
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override ProfilerMarker profilerMarker
	{
		 get { } //Length: 60
	}

	private static VisualTreeStyleUpdater`2() { }

	public VisualTreeStyleUpdater`2() { }

	protected void ApplyStyles() { }

	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public override ProfilerMarker get_profilerMarker() { }

	public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	public override void Update() { }

}

