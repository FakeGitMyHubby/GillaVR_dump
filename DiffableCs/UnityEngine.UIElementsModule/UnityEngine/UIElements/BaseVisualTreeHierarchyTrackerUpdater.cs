namespace UnityEngine.UIElements;

internal abstract class BaseVisualTreeHierarchyTrackerUpdater : BaseVisualTreeUpdater
{
	private class FocusRingRecord
	{
		public int m_AutoIndex; //Field offset: 0x10
		public Focusable m_Focusable; //Field offset: 0x18
		public bool m_IsSlot; //Field offset: 0x20
		public List<FocusRingRecord> m_ScopeNavigationOrder; //Field offset: 0x28

		public FocusRingRecord() { }

	}

	private State m_State; //Field offset: 0x28
	private VisualElement m_CurrentChangeElement; //Field offset: 0x30
	private VisualElement m_CurrentChangeParent; //Field offset: 0x38

	protected BaseVisualTreeHierarchyTrackerUpdater() { }

	protected abstract void OnHierarchyChange(VisualElement ve, HierarchyChangeType type) { }

	public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	private void ProcessAddOrMove(VisualElement ve) { }

	private void ProcessNewChange(VisualElement ve) { }

	private void ProcessRemove(VisualElement ve) { }

	public override void Update() { }

}

