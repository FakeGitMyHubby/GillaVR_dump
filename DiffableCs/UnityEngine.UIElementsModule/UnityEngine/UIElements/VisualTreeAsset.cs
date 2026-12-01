namespace UnityEngine.UIElements;

public class VisualTreeAsset : ScriptableObject
{
	private sealed class <>c__DisplayClass80_0
	{
		public VisualElementAsset childVea; //Field offset: 0x10

		public <>c__DisplayClass80_0() { }

		internal bool <CloneSetupRecursively>b__0(SlotUsageEntry u) { }

	}

	private struct <>c__DisplayClass91_0
	{
		public VisualElementAsset asset; //Field offset: 0x0

	}

	private sealed class <DepthFirstTraversal>d__99 : T, IEnumerator<IProperty<TContainer>>, T, IEnumerator<IProperty<TContainer>>, T
	{
		private int <>1__state; //Field offset: 0x10
		private UxmlAsset <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private UxmlAsset asset; //Field offset: 0x28
		public UxmlAsset <>3__asset; //Field offset: 0x30
		public VisualTreeAsset <>4__this; //Field offset: 0x38
		private int <i>5__2; //Field offset: 0x40
		private IEnumerator<UxmlAsset> <>7__wrap2; //Field offset: 0x48

		private UxmlAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.UxmlAsset>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <DepthFirstTraversal>d__99(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<UxmlAsset> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.UxmlAsset>.GetEnumerator() { }

		private UxmlAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.UxmlAsset>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <DepthFirstTraversalOfType>d__98`1 : IEnumerator<IProperty<TSet>>, T, IEnumerator<IProperty<KeyValuePair<TKey, TValue>>>, T, IEnumerator<KVPair<TKey, TValue>>
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public VisualTreeAsset <>4__this; //Field offset: 0x0
		private IEnumerator<UxmlAsset> <>7__wrap1; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <DepthFirstTraversalOfType>d__98`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <get_stylesheets>d__50 : T, IEnumerator<KVPair<TKey, TValue>>, T, IEnumerator<KdTreeNode<TKey, TValue>>, T
	{
		private int <>1__state; //Field offset: 0x10
		private StyleSheet <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public VisualTreeAsset <>4__this; //Field offset: 0x28
		private PooledObject<HashSet<StyleSheet>> <setHandle>5__2; //Field offset: 0x30
		private HashSet<StyleSheet> <sent>5__3; //Field offset: 0x40
		private PooledObject<List<UxmlAsset>> <_>5__4; //Field offset: 0x48
		private Enumerator<UxmlAsset> <>7__wrap4; //Field offset: 0x58
		private VisualElementAsset <vea>5__6; //Field offset: 0x70
		private Enumerator<StyleSheet> <>7__wrap6; //Field offset: 0x78
		private Enumerator<string> <>7__wrap7; //Field offset: 0x90

		private StyleSheet System.Collections.Generic.IEnumerator<UnityEngine.UIElements.StyleSheet>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <get_stylesheets>d__50(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private void <>m__Finally5() { }

		private bool MoveNext() { }

		private IEnumerator<StyleSheet> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.StyleSheet>.GetEnumerator() { }

		private StyleSheet System.Collections.Generic.IEnumerator<UnityEngine.UIElements.StyleSheet>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private struct AssetEntry
	{
		private string m_Path; //Field offset: 0x0
		private string m_TypeFullName; //Field offset: 0x8
		private LazyLoadReference<Object> m_AssetReference; //Field offset: 0x10
		private EntityId m_EntityId; //Field offset: 0x18
		private Type m_CachedType; //Field offset: 0x20

		public Object asset
		{
			 get { } //Length: 124
		}

		public string path
		{
			 get { } //Length: 8
		}

		public Type type
		{
			 get { } //Length: 140
		}

		public AssetEntry(string path, Type type, Object asset) { }

		public Object get_asset() { }

		public string get_path() { }

		public Type get_type() { }

	}

	internal delegate AuthoringIdConflictResolvedHandler
	{

		public AuthoringIdConflictResolvedHandler(object object, nint method) { }

		public virtual void Invoke(UxmlAsset asset, int oldId, int newId) { }

	}

	internal struct SlotDefinition
	{
		public string name; //Field offset: 0x0
		public int insertionPointId; //Field offset: 0x8

	}

	internal struct SlotUsageEntry
	{
		public string slotName; //Field offset: 0x0
		public int assetId; //Field offset: 0x8

	}

	internal struct UsingEntry
	{
		internal static readonly IComparer<UsingEntry> comparer; //Field offset: 0x0
		public string alias; //Field offset: 0x0
		public string path; //Field offset: 0x8
		public VisualTreeAsset asset; //Field offset: 0x10

		private static UsingEntry() { }

		public UsingEntry(string alias, VisualTreeAsset asset) { }

		public UsingEntry(string alias, string path) { }

	}

	private class UsingEntryComparer : IEnumerator<IProperty<TValue>>
	{

		public UsingEntryComparer() { }

		public int Compare(UsingEntry x, UsingEntry y) { }

	}

	public enum UxmlAttributeFlags : byte
	{
		Ignore = null,
		OverriddenInUxml = null,
		DefaultValue = null,
	}

	internal static string NoRegisteredFactoryErrorMessage; //Field offset: 0x0
	internal const string TemplateAliasExistsError = null; //Field offset: 0x0
	private static readonly Dictionary<string, VisualElement> s_TemporarySlotInsertionPoints; //Field offset: 0x8
	private static readonly List<int> s_VeaIdsPath; //Field offset: 0x10
	private bool m_ImportedWithErrors; //Field offset: 0x18
	private bool m_HasEditorElements; //Field offset: 0x19
	private bool m_HasUpdatedUrls; //Field offset: 0x1A
	private bool m_ImportedWithWarnings; //Field offset: 0x1B
	private bool m_ImportedWithObsoleteAttributeNames; //Field offset: 0x1C
	private List<UsingEntry> m_Usings; //Field offset: 0x20
	internal StyleSheet inlineSheet; //Field offset: 0x28
	private VisualElementAsset m_VisualTree; //Field offset: 0x30
	private Dictionary<int, UxmlAsset> m_UsedIds; //Field offset: 0x38
	private AuthoringIdConflictResolvedHandler onAuthoringIdConflictResolved; //Field offset: 0x40
	private List<AssetEntry> m_AssetEntries; //Field offset: 0x48
	private List<SlotDefinition> m_Slots; //Field offset: 0x50
	private int m_ContentContainerId; //Field offset: 0x58
	private int m_ContentHash; //Field offset: 0x5C

	internal event AuthoringIdConflictResolvedHandler onAuthoringIdConflictResolved
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	internal int contentContainerId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int contentHash
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool hasEditorElements
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool importedWithErrors
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal bool importedWithObsoleteAttributeNames
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool importedWithWarnings
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal bool importerWithUpdatedUrls
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal List<SlotDefinition> slots
	{
		 get { } //Length: 8
	}

	public IEnumerable<StyleSheet> stylesheets
	{
		 get { } //Length: 128
	}

	public IEnumerable<VisualTreeAsset> templateDependencies
	{
		 get { } //Length: 128
	}

	private Dictionary<int, UxmlAsset> UsedIds
	{
		 get { } //Length: 144
	}

	internal List<UsingEntry> usings
	{
		 get { } //Length: 8
	}

	internal VisualElementAsset visualTree
	{
		 get { } //Length: 136
	}

	internal VisualElementAsset visualTreeNoAlloc
	{
		 get { } //Length: 8
	}

	private static VisualTreeAsset() { }

	public VisualTreeAsset() { }

	internal static VisualElement <Create>g__CreateError|91_0(ref <>c__DisplayClass91_0 unnamed_param_0) { }

	internal void add_onAuthoringIdConflictResolved(AuthoringIdConflictResolvedHandler value) { }

	internal VisualElementAsset AddElementOfType(VisualElementAsset parent, string fullTypeName) { }

	internal UxmlObjectAsset AddUxmlObject(UxmlAsset parent, string fieldUxmlName, string fullTypeName, UxmlNamespaceDefinition xmlNamespace = null) { }

	internal bool AssetEntryExists(string path, Type type) { }

	private static void AssignClassListFromAssetToElement(VisualElementAsset asset, VisualElement element) { }

	private static void AssignStyleSheetFromAssetToElement(VisualElementAsset asset, VisualElement element) { }

	private void Awake__Internal() { }

	private void CacheExistingIds() { }

	private VisualElement CloneSetupRecursively(VisualElementAsset asset, CreationContext context, DocumentNode parentAuthoringNode) { }

	internal void CloneTree(VisualElement target, CreationContext cc, DocumentNode parentAuthoringNode) { }

	public void CloneTree(VisualElement target, out int firstElementIndex, out int elementAddedCount) { }

	public void CloneTree(VisualElement target) { }

	public TemplateContainer CloneTree(string bindingPath) { }

	public TemplateContainer CloneTree() { }

	internal void CloneTree(VisualElement target, out int firstElementIndex, out int elementAddedCount, out VisualElementAssetReferenceTable referenceTable) { }

	public void CloneTree(VisualElement target, out VisualElementAssetReferenceTable referenceTable) { }

	internal static VisualElement Create(VisualElementAsset asset, CreationContext ctx, DocumentNode parentAuthoringNode = null) { }

	internal IEnumerable<UxmlAsset> DepthFirstTraversal(UxmlAsset asset) { }

	internal IEnumerable<UxmlAsset> DepthFirstTraversal() { }

	internal int DepthFirstTraversalIndexOf(UxmlAsset uxmlAsset) { }

	internal IEnumerable<TTraits> DepthFirstTraversalOfType() { }

	internal static int GenerateNewId(UxmlAsset uxmlAsset, int siblingIndex, Dictionary<int, UxmlAsset> excludeIds) { }

	internal static int GenerateNewId(UxmlAsset uxmlAsset, Dictionary<int, UxmlAsset> excludeIds) { }

	internal int GenerateNewId(UxmlAsset vea) { }

	internal int get_contentContainerId() { }

	public int get_contentHash() { }

	internal bool get_hasEditorElements() { }

	public bool get_importedWithErrors() { }

	internal bool get_importedWithObsoleteAttributeNames() { }

	public bool get_importedWithWarnings() { }

	internal bool get_importerWithUpdatedUrls() { }

	internal List<SlotDefinition> get_slots() { }

	public IEnumerable<StyleSheet> get_stylesheets() { }

	public IEnumerable<VisualTreeAsset> get_templateDependencies() { }

	private Dictionary<int, UxmlAsset> get_UsedIds() { }

	internal List<UsingEntry> get_usings() { }

	internal VisualElementAsset get_visualTree() { }

	internal VisualElementAsset get_visualTreeNoAlloc() { }

	internal TCreatedType GetAsset(string path) { }

	internal Object GetAsset(string path, Type type) { }

	internal Type GetAssetType(string path) { }

	internal StyleSheet GetOrCreateInlineStyleSheet() { }

	private static int GetStableHashCode(string str) { }

	internal IBaseUxmlObjectFactory GetUxmlObjectFactory(UxmlObjectAsset uxmlObjectAsset) { }

	private static void HarmonizeIds(UxmlAsset uxmlAsset, int siblingIndex) { }

	internal static void HarmonizeIds(VisualTreeAsset vta) { }

	private bool IdExists(int id) { }

	private void InsertUsingEntry(UsingEntry entry) { }

	internal TemplateContainer Instantiate(out VisualElementAssetReferenceTable referenceTable) { }

	public TemplateContainer Instantiate(string bindingPath) { }

	public TemplateContainer Instantiate() { }

	internal void RegisterAssetEntry(string path, Type type, Object asset) { }

	internal void RegisterId(UxmlAsset uxmlAsset, int siblingIndex = null) { }

	internal void RegisterTemplate(string templateName, VisualTreeAsset asset) { }

	internal void RegisterTemplate(string templateName, string path) { }

	internal void remove_onAuthoringIdConflictResolved(AuthoringIdConflictResolvedHandler value) { }

	private void RemoveUsingEntry(UsingEntry entry) { }

	internal VisualElementAsset ReparentElementInDocument(VisualElementAsset vea, VisualElementAsset newParent, int index = null) { }

	internal VisualTreeAsset ResolveTemplate(string templateName) { }

	internal void set_contentContainerId(int value) { }

	public void set_contentHash(int value) { }

	internal void set_hasEditorElements(bool value) { }

	internal void set_importedWithErrors(bool value) { }

	internal void set_importedWithObsoleteAttributeNames(bool value) { }

	internal void set_importedWithWarnings(bool value) { }

	internal void set_importerWithUpdatedUrls(bool value) { }

	internal void SetRootAsset(VisualElementAsset root) { }

	internal void SetupReferences() { }

	internal void Swallow(VisualElementAsset parent, VisualTreeAsset other) { }

	internal static void SwallowStyleRule(VisualTreeAsset previous, VisualTreeAsset next, VisualElementAsset vea) { }

	internal bool TemplateExists(string templateName) { }

	internal void TransferAssetEntries(VisualTreeAsset otherVta) { }

	internal bool TryGetSlotInsertionPoint(int insertionPointId, out string slotName) { }

	internal bool TryGetUsingEntry(string templateName, out UsingEntry entry) { }

	internal bool TryRegisterTemplate(string templateName, VisualTreeAsset asset) { }

	internal bool TryUnregisterTemplate(string templateName) { }

	internal void UnregisterId(UxmlAsset uxmlAsset) { }

}

