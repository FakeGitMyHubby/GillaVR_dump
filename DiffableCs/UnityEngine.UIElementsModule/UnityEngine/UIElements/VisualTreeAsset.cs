namespace UnityEngine.UIElements;

[HelpURL("UIE-VisualTree-landing")]
public class VisualTreeAsset : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass80_0
	{
		public VisualElementAsset childVea; //Field offset: 0x10

		public <>c__DisplayClass80_0() { }

		internal bool <CloneSetupRecursively>b__0(SlotUsageEntry u) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass91_0
	{
		public VisualElementAsset asset; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <DepthFirstTraversal>d__99 : T, TValue, T, V, T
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
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <DepthFirstTraversal>d__99(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<UxmlAsset> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.UxmlAsset>.GetEnumerator() { }

		[DebuggerHidden]
		private UxmlAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.UxmlAsset>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <DepthFirstTraversalOfType>d__98`1 : V, T, V, T, TElement
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public VisualTreeAsset <>4__this; //Field offset: 0x0
		private IEnumerator<UxmlAsset> <>7__wrap1; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <DepthFirstTraversalOfType>d__98`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <get_stylesheets>d__50 : T, T2, T, T2, T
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
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <get_stylesheets>d__50(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private void <>m__Finally5() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<StyleSheet> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.StyleSheet>.GetEnumerator() { }

		[DebuggerHidden]
		private StyleSheet System.Collections.Generic.IEnumerator<UnityEngine.UIElements.StyleSheet>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private struct AssetEntry
	{
		[SerializeField]
		private string m_Path; //Field offset: 0x0
		[SerializeField]
		private string m_TypeFullName; //Field offset: 0x8
		[SerializeField]
		private LazyLoadReference<Object> m_AssetReference; //Field offset: 0x10
		[SerializeField]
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
		[SerializeField]
		public string name; //Field offset: 0x0
		[SerializeField]
		public int insertionPointId; //Field offset: 0x8

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal struct SlotUsageEntry
	{
		[SerializeField]
		public string slotName; //Field offset: 0x0
		[SerializeField]
		public int assetId; //Field offset: 0x8

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal struct UsingEntry
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal static readonly IComparer<UsingEntry> comparer; //Field offset: 0x0
		[SerializeField]
		public string alias; //Field offset: 0x0
		[SerializeField]
		public string path; //Field offset: 0x8
		[SerializeField]
		public VisualTreeAsset asset; //Field offset: 0x10

		private static UsingEntry() { }

		public UsingEntry(string alias, VisualTreeAsset asset) { }

		public UsingEntry(string alias, string path) { }

	}

	private class UsingEntryComparer : TResult
	{

		public UsingEntryComparer() { }

		public int Compare(UsingEntry x, UsingEntry y) { }

	}

	[Flags]
	public enum UxmlAttributeFlags : byte
	{
		Ignore = null,
		OverriddenInUxml = null,
		DefaultValue = null,
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static string NoRegisteredFactoryErrorMessage; //Field offset: 0x0
	internal const string TemplateAliasExistsError = null; //Field offset: 0x0
	private static readonly Dictionary<string, VisualElement> s_TemporarySlotInsertionPoints; //Field offset: 0x8
	private static readonly List<int> s_VeaIdsPath; //Field offset: 0x10
	[SerializeField]
	private bool m_ImportedWithErrors; //Field offset: 0x18
	[SerializeField]
	private bool m_HasEditorElements; //Field offset: 0x19
	[SerializeField]
	private bool m_HasUpdatedUrls; //Field offset: 0x1A
	[SerializeField]
	private bool m_ImportedWithWarnings; //Field offset: 0x1B
	[SerializeField]
	private bool m_ImportedWithObsoleteAttributeNames; //Field offset: 0x1C
	[SerializeField]
	private List<UsingEntry> m_Usings; //Field offset: 0x20
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleSheet inlineSheet; //Field offset: 0x28
	[SerializeReference]
	private VisualElementAsset m_VisualTree; //Field offset: 0x30
	private Dictionary<int, UxmlAsset> m_UsedIds; //Field offset: 0x38
	[CompilerGenerated]
	private AuthoringIdConflictResolvedHandler onAuthoringIdConflictResolved; //Field offset: 0x40
	[SerializeField]
	private List<AssetEntry> m_AssetEntries; //Field offset: 0x48
	[SerializeField]
	private List<SlotDefinition> m_Slots; //Field offset: 0x50
	[SerializeField]
	private int m_ContentContainerId; //Field offset: 0x58
	[SerializeField]
	private int m_ContentHash; //Field offset: 0x5C

	internal event AuthoringIdConflictResolvedHandler onAuthoringIdConflictResolved
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	internal int contentContainerId
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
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

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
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
		[IteratorStateMachine(typeof(<get_stylesheets>d__50))]
		 get { } //Length: 128
	}

	public IEnumerable<VisualTreeAsset> templateDependencies
	{
		[IteratorStateMachine(typeof(<get_templateDependencies>d__34))]
		 get { } //Length: 128
	}

	private Dictionary<int, UxmlAsset> UsedIds
	{
		 get { } //Length: 144
	}

	internal List<UsingEntry> usings
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 8
	}

	internal VisualElementAsset visualTree
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 136
	}

	internal VisualElementAsset visualTreeNoAlloc
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 8
	}

	private static VisualTreeAsset() { }

	public VisualTreeAsset() { }

	[CompilerGenerated]
	internal static VisualElement <Create>g__CreateError|91_0(ref <>c__DisplayClass91_0 unnamed_param_0) { }

	[CompilerGenerated]
	internal void add_onAuthoringIdConflictResolved(AuthoringIdConflictResolvedHandler value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal VisualElementAsset AddElementOfType(VisualElementAsset parent, string fullTypeName) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal UxmlObjectAsset AddUxmlObject(UxmlAsset parent, string fieldUxmlName, string fullTypeName, UxmlNamespaceDefinition xmlNamespace = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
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

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static VisualElement Create(VisualElementAsset asset, CreationContext ctx, DocumentNode parentAuthoringNode = null) { }

	[IteratorStateMachine(typeof(<DepthFirstTraversal>d__99))]
	internal IEnumerable<UxmlAsset> DepthFirstTraversal(UxmlAsset asset) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal IEnumerable<UxmlAsset> DepthFirstTraversal() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int DepthFirstTraversalIndexOf(UxmlAsset uxmlAsset) { }

	[IteratorStateMachine(typeof(<DepthFirstTraversalOfType>d__98`1))]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal IEnumerable<T> DepthFirstTraversalOfType() { }

	internal static int GenerateNewId(UxmlAsset uxmlAsset, int siblingIndex, Dictionary<int, UxmlAsset> excludeIds) { }

	internal static int GenerateNewId(UxmlAsset uxmlAsset, Dictionary<int, UxmlAsset> excludeIds) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int GenerateNewId(UxmlAsset vea) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int get_contentContainerId() { }

	public int get_contentHash() { }

	internal bool get_hasEditorElements() { }

	public bool get_importedWithErrors() { }

	internal bool get_importedWithObsoleteAttributeNames() { }

	public bool get_importedWithWarnings() { }

	internal bool get_importerWithUpdatedUrls() { }

	internal List<SlotDefinition> get_slots() { }

	[IteratorStateMachine(typeof(<get_stylesheets>d__50))]
	public IEnumerable<StyleSheet> get_stylesheets() { }

	[IteratorStateMachine(typeof(<get_templateDependencies>d__34))]
	public IEnumerable<VisualTreeAsset> get_templateDependencies() { }

	private Dictionary<int, UxmlAsset> get_UsedIds() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<UsingEntry> get_usings() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal VisualElementAsset get_visualTree() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal VisualElementAsset get_visualTreeNoAlloc() { }

	internal T GetAsset(string path) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Object GetAsset(string path, Type type) { }

	internal Type GetAssetType(string path) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleSheet GetOrCreateInlineStyleSheet() { }

	private static int GetStableHashCode(string str) { }

	internal IBaseUxmlObjectFactory GetUxmlObjectFactory(UxmlObjectAsset uxmlObjectAsset) { }

	private static void HarmonizeIds(UxmlAsset uxmlAsset, int siblingIndex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static void HarmonizeIds(VisualTreeAsset vta) { }

	private bool IdExists(int id) { }

	private void InsertUsingEntry(UsingEntry entry) { }

	internal TemplateContainer Instantiate(out VisualElementAssetReferenceTable referenceTable) { }

	public TemplateContainer Instantiate(string bindingPath) { }

	public TemplateContainer Instantiate() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RegisterAssetEntry(string path, Type type, Object asset) { }

	internal void RegisterId(UxmlAsset uxmlAsset, int siblingIndex = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal void RegisterTemplate(string templateName, VisualTreeAsset asset) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RegisterTemplate(string templateName, string path) { }

	[CompilerGenerated]
	internal void remove_onAuthoringIdConflictResolved(AuthoringIdConflictResolvedHandler value) { }

	private void RemoveUsingEntry(UsingEntry entry) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal VisualElementAsset ReparentElementInDocument(VisualElementAsset vea, VisualElementAsset newParent, int index = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualTreeAsset ResolveTemplate(string templateName) { }

	internal void set_contentContainerId(int value) { }

	public void set_contentHash(int value) { }

	internal void set_hasEditorElements(bool value) { }

	internal void set_importedWithErrors(bool value) { }

	internal void set_importedWithObsoleteAttributeNames(bool value) { }

	internal void set_importedWithWarnings(bool value) { }

	internal void set_importerWithUpdatedUrls(bool value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetRootAsset(VisualElementAsset root) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetupReferences() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal void Swallow(VisualElementAsset parent, VisualTreeAsset other) { }

	internal static void SwallowStyleRule(VisualTreeAsset previous, VisualTreeAsset next, VisualElementAsset vea) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal bool TemplateExists(string templateName) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void TransferAssetEntries(VisualTreeAsset otherVta) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryGetSlotInsertionPoint(int insertionPointId, out string slotName) { }

	internal bool TryGetUsingEntry(string templateName, out UsingEntry entry) { }

	internal bool TryRegisterTemplate(string templateName, VisualTreeAsset asset) { }

	internal bool TryUnregisterTemplate(string templateName) { }

	internal void UnregisterId(UxmlAsset uxmlAsset) { }

}

