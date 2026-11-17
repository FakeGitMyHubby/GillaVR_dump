namespace UnityEngine.UIElements;

public sealed class VisualElementAssetReferenceTable : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Vector3 <.cctor>b__48_0(Vector2 p) { }

	}

	public class DocumentNode : ElementNode
	{
		internal readonly Dictionary<int, ElementNode> m_Children; //Field offset: 0x18

		internal DocumentNode() { }

		internal ElementNode AddElement(int id, VisualElement visualElement) { }

		internal override void ReleaseToPool() { }

	}

	public class ElementNode : T2
	{
		internal GCHandle m_VisualElementHandle; //Field offset: 0x10

		public VisualElement visualElement
		{
			 set { } //Length: 68
		}

		internal ElementNode() { }

		public void Dispose() { }

		protected virtual void Dispose(bool disposing) { }

		protected override void Finalize() { }

		internal void ReleaseHandle() { }

		internal virtual void ReleaseToPool() { }

		public void set_visualElement(VisualElement value) { }

	}

	internal static readonly ObjectPool<ElementNode> s_ElementNodePool; //Field offset: 0x0
	internal static readonly ObjectPool<DocumentNode> s_DocumentNodePool; //Field offset: 0x8
	internal static readonly ObjectPool<VisualElementAssetReferenceTable> s_TablePool; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"root", "path"})]
	internal readonly Dictionary<ValueTuple<ElementNode, AuthoringIdPath>, GCHandle> m_CachedReferences; //Field offset: 0x10
	[CompilerGenerated]
	private DocumentNode <root>k__BackingField; //Field offset: 0x18

	public DocumentNode root
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static VisualElementAssetReferenceTable() { }

	private VisualElementAssetReferenceTable() { }

	internal static VisualElementAssetReferenceTable Create(VisualElement rootElement) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	private void FreeCachedReference() { }

	[CompilerGenerated]
	public DocumentNode get_root() { }

	public void ReleaseToPool() { }

	[CompilerGenerated]
	private void set_root(DocumentNode value) { }

}

