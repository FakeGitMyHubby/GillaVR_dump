namespace UnityEngine.UIElements;

internal sealed class VisualTreeUpdater : IEnumerator<KeyValuePair<TKey, TValue>>
{
	private sealed class <>c
	{
		public static readonly <>c<TProfiler> <>9; //Field offset: 0x0
		public static Comparison<SelectorMatchRecord> <>9__28_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <ProcessMatchedRules>b__28_0(SelectorMatchRecord a, SelectorMatchRecord b) { }

	}

	private BaseVisualElementPanel m_Panel; //Field offset: 0x10
	private UpdaterArray m_UpdaterArray; //Field offset: 0x18

	public VisualTreeUpdater(BaseVisualElementPanel panel) { }

	public void Dispose() { }

	public IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase) { }

	public void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	private void SetDefaultUpdaters() { }

	public void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase) { }

	public void SetUpdater(VisualTreeUpdatePhase phase) { }

	public void UpdateVisualTreePhase(VisualTreeUpdatePhase phase) { }

}

