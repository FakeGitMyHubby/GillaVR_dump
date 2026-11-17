namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class VisualTreeStyleUpdaterTraversal`1 : HierarchyTraversal
{
	[CompilerGenerated]
	private static class <>O
	{
		public static Action<VisualElement, MatchResultInfo> <0>__OnProcessMatchResult; //Field offset: 0x0

	}

	private enum State : int
	{
		Waiting = null,
		TrackingAddOrMove = null,
		TrackingRemove = null,
	}

	private StyleVariableContext m_ProcessVarContext; //Field offset: 0x0
	private HashSet<VisualElement> m_UpdateList; //Field offset: 0x0
	private HashSet<VisualElement> m_ParentList; //Field offset: 0x0
	private List<SelectorMatchRecord> m_TempMatchResults; //Field offset: 0x0
	[CompilerGenerated]
	private float <currentPixelsPerPoint>k__BackingField; //Field offset: 0x0
	private StyleMatchingContext m_StyleMatchingContext; //Field offset: 0x0
	private StylePropertyReader m_StylePropertyReader; //Field offset: 0x0
	[CompilerGenerated]
	private BaseVisualElementPanel <currentPanel>k__BackingField; //Field offset: 0x0
	private readonly List<StylePropertyId> m_AnimatedProperties; //Field offset: 0x0

	private BaseVisualElementPanel currentPanel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private float currentPixelsPerPoint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public VisualTreeStyleUpdaterTraversal`1() { }

	public void AddChangedElement(VisualElement ve, VersionChangeType versionChangeType) { }

	internal void CancelAnimationsWithNoTransitionProperty(ComputedTransitionProperty[] computedTransitions, VisualElement element, ref ComputedStyle newStyle) { }

	public void Clear() { }

	private void ForceUpdateTransitions(VisualElement element) { }

	[CompilerGenerated]
	private BaseVisualElementPanel get_currentPanel() { }

	[CompilerGenerated]
	private float get_currentPixelsPerPoint() { }

	private static void OnProcessMatchResult(VisualElement current, MatchResultInfo info) { }

	public void PrepareTraversal(BaseVisualElementPanel panel, float pixelsPerPoint) { }

	private ComputedStyle ProcessMatchedRules(VisualElement element, List<SelectorMatchRecord> matchingSelectors) { }

	private void ProcessMatchedVariables(StyleSheet sheet, StyleRule rule) { }

	private void ProcessTransitions(ComputedTransitionProperty[] computedTransitions, VisualElement element, ref ComputedStyle oldStyle, ref ComputedStyle newStyle) { }

	private void PropagateToChildren(VisualElement ve) { }

	private void PropagateToParents(VisualElement ve) { }

	[CompilerGenerated]
	private void set_currentPanel(BaseVisualElementPanel value) { }

	[CompilerGenerated]
	private void set_currentPixelsPerPoint(float value) { }

	protected bool ShouldSkipElement(VisualElement element) { }

	public override void TraverseRecursive(VisualElement element, int depth) { }

}

