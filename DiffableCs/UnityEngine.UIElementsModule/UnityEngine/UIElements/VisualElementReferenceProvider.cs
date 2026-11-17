namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
internal class VisualElementReferenceProvider : T2
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ElementNode <.cctor>b__20_0() { }

		internal void <.cctor>b__20_1(ElementNode node) { }

		internal DocumentNode <.cctor>b__20_2() { }

		internal void <.cctor>b__20_3(DocumentNode node) { }

		internal VisualElementAssetReferenceTable <.cctor>b__20_4() { }

		internal void <.cctor>b__20_5(VisualElementAssetReferenceTable node) { }

	}

	private Dictionary<IVisualElementReferenceHandler, int> m_DeferredOperations; //Field offset: 0x10
	internal readonly List<GCHandle> m_VisualElementReferences; //Field offset: 0x18
	private VisualElementAssetReferenceTable m_ReferenceTable; //Field offset: 0x20
	internal bool m_Invoking; //Field offset: 0x28
	private VisualElementAssetReferenceTable m_CurrentTable; //Field offset: 0x30

	public VisualElementReferenceProvider() { }

	public virtual void Add(IVisualElementReferenceHandler handler) { }

	private void ClearHandles() { }

	private static void ClearReferences(IVisualElementReferenceHandler handler) { }

	public bool Contains(IVisualElementReferenceHandler handler) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	private void Invoke(Action<IVisualElementReferenceHandler> action) { }

	private void InvokeResolveReferences(VisualElementAssetReferenceTable table) { }

	public virtual void Remove(IVisualElementReferenceHandler handler) { }

	private void ResolveReferences(IVisualElementReferenceHandler handler) { }

	public void ResolveReferences(VisualElementAssetReferenceTable table) { }

	public void UnloadReferences() { }

}

