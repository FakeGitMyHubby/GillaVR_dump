namespace UnityEngine.UIElements;

[HelpURL("UIE-USS")]
public class StyleSheet : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<StyleSelectorPart, string> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__11_0(StyleSelectorPart p) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal struct ImportStruct
	{
		public StyleSheet styleSheet; //Field offset: 0x0
		public string[] mediaQueries; //Field offset: 0x8

	}

	[Flags]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal enum RebuildOptions : int
	{
		None = null,
		Synchronous = null,
	}

	private bool m_RequiresRebuild; //Field offset: 0x18
	[SerializeField]
	private bool m_ImportedWithErrors; //Field offset: 0x19
	[SerializeField]
	private bool m_ImportedWithWarnings; //Field offset: 0x1A
	[SerializeField]
	private StyleRule[] m_Rules; //Field offset: 0x20
	[SerializeField]
	internal ResourcePath[] resourcePaths; //Field offset: 0x28
	[SerializeField]
	internal float[] floats; //Field offset: 0x30
	[SerializeField]
	internal Dimension[] dimensions; //Field offset: 0x38
	[SerializeField]
	internal Color[] colors; //Field offset: 0x40
	[SerializeField]
	internal string[] strings; //Field offset: 0x48
	[SerializeField]
	internal Object[] assets; //Field offset: 0x50
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal ImportStruct[] imports; //Field offset: 0x58
	[SerializeField]
	private List<StyleSheet> m_FlattenedImportedStyleSheets; //Field offset: 0x60
	[SerializeField]
	private int m_ContentHash; //Field offset: 0x68
	[SerializeField]
	internal ScalableImage[] scalableImages; //Field offset: 0x70
	internal Dictionary<string, StyleComplexSelector>[] m_Tables; //Field offset: 0x78
	internal int nonEmptyTablesMask; //Field offset: 0x80
	internal StyleComplexSelector firstRootSelector; //Field offset: 0x88
	internal StyleComplexSelector firstWildCardSelector; //Field offset: 0x90
	private bool m_IsDefaultStyleSheet; //Field offset: 0x98

	public int contentHash
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal List<StyleSheet> flattenedRecursiveImports
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 8
	}

	public bool importedWithErrors
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool importedWithWarnings
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool isDefaultStyleSheet
	{
		 get { } //Length: 8
		 set { } //Length: 372
	}

	internal StyleRule[] rules
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 8
	}

	internal Dictionary<string, StyleComplexSelector>[] tables
	{
		 get { } //Length: 632
	}

	public StyleSheet() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal void AddImportAtIndex(int index, ImportStruct import) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleRule AddRule(string selector) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleRule AddRule() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleRule AddRuleAtIndex(int index, string selector) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleRule AddRuleAtIndex(int index) { }

	internal int AddValue(Object value) { }

	internal int AddValue(StyleValueKeyword keyword) { }

	internal int AddValue(StyleValueFunction function) { }

	internal int AddValue(Enum value) { }

	internal int AddValue(float value) { }

	internal int AddValue(Color value) { }

	internal int AddValue(ScalableImage value) { }

	internal int AddValue(string value) { }

	internal int AddValue(ResourcePath value) { }

	internal int AddValue(ResolvedResourcePath value) { }

	internal int AddValue(Dimension value) { }

	private int AddValueToArray(ref T[] array, T value) { }

	private T CheckAccess(T[] list, StyleValueType type, StyleValueHandle handle) { }

	internal void FlattenImportedStyleSheetsRecursive() { }

	private void FlattenImportedStyleSheetsRecursive(StyleSheet sheet) { }

	public int get_contentHash() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<StyleSheet> get_flattenedRecursiveImports() { }

	public bool get_importedWithErrors() { }

	public bool get_importedWithWarnings() { }

	internal bool get_isDefaultStyleSheet() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleRule[] get_rules() { }

	internal Dictionary<string, StyleComplexSelector>[] get_tables() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleSheet GetStyleSheetImportAtIndex(int index) { }

	private int InsertValueInArray(ref T[] array, int index, T value) { }

	private void MarkAsChanged() { }

	internal virtual void OnEnable() { }

	internal Angle ReadAngle(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Object ReadAssetReference(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Color ReadColor(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Dimension ReadDimension(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadEnum(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TEnum ReadEnum(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal float ReadFloat(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleValueFunction ReadFunction(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadFunctionName(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleValueKeyword ReadKeyword(StyleValueHandle handle) { }

	internal Length ReadLength(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadMissingAssetReferenceUrl(StyleValueHandle handle) { }

	internal Ratio ReadRatio(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ResolvedResourcePath ReadResourcePath(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ScalableImage ReadScalableImage(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadString(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StylePropertyName ReadStylePropertyName(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TimeValue ReadTimeValue(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadVariable(StyleValueHandle handle) { }

	internal void RebuildIfNecessary() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal void RemoveImport(int index) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal bool RemoveRule(StyleRule rule) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RemoveRule(int ruleIndex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RequestRebuild(RebuildOptions options = null) { }

	public void set_contentHash(int value) { }

	internal void set_importedWithErrors(bool value) { }

	internal void set_importedWithWarnings(bool value) { }

	internal void set_isDefaultStyleSheet(bool value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetRules(StyleRule[] newRules) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal void SetStyleSheetImportAtIndex(int index, StyleSheet styleSheet) { }

	internal void SetupReferences() { }

	private bool TryCheckAccess(T[] list, StyleValueType type, StyleValueHandle handle, out T value) { }

	internal bool TryReadAngle(StyleValueHandle handle, out Angle value) { }

	internal bool TryReadAssetReference(StyleValueHandle handle, out Object value) { }

	internal bool TryReadColor(StyleValueHandle handle, out Color value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryReadDimension(StyleValueHandle handle, out Dimension value) { }

	internal bool TryReadEnum(StyleValueHandle handle, out TEnum value) { }

	internal bool TryReadEnum(StyleValueHandle handle, out string value) { }

	internal bool TryReadFloat(StyleValueHandle handle, out float value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryReadFunction(StyleValueHandle handle, out StyleValueFunction value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryReadKeyword(StyleValueHandle handle, out StyleValueKeyword value) { }

	internal bool TryReadLength(StyleValueHandle handle, out Length value) { }

	internal bool TryReadMissingAssetReferenceUrl(StyleValueHandle handle, out string value) { }

	internal bool TryReadRatio(StyleValueHandle handle, out Ratio ratio) { }

	internal bool TryReadResourcePath(StyleValueHandle handle, out ResolvedResourcePath value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryReadScalableImage(StyleValueHandle handle, out ScalableImage value) { }

	internal bool TryReadString(StyleValueHandle handle, out string value) { }

	internal bool TryReadStylePropertyName(StyleValueHandle handle, out StylePropertyName value) { }

	internal bool TryReadTimeValue(StyleValueHandle handle, out TimeValue value) { }

	internal bool TryReadVariable(StyleValueHandle handle, out string value) { }

	internal void WriteAngle(ref StyleValueHandle handle, Angle value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteAssetReference(ref StyleValueHandle handle, Object value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteColor(ref StyleValueHandle handle, Color color) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteCommaSeparator(ref StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteDimension(ref StyleValueHandle handle, Dimension dimension) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteEnum(ref StyleValueHandle handle, TEnum value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteEnumAsString(ref StyleValueHandle handle, string valueStr) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteFloat(ref StyleValueHandle handle, float value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteFunction(ref StyleValueHandle handle, StyleValueFunction function) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteKeyword(ref StyleValueHandle handle, StyleValueKeyword value) { }

	internal void WriteLength(ref StyleValueHandle handle, Length value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteMissingAssetReferenceUrl(ref StyleValueHandle handle, string assetReference) { }

	internal void WriteRatio(ref StyleValueHandle handle, Ratio value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteResourcePath(ref StyleValueHandle handle, ResolvedResourcePath resolvedResource) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteScalableImage(ref StyleValueHandle handle, ScalableImage scalableImage) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteString(ref StyleValueHandle handle, string value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteStylePropertyName(ref StyleValueHandle handle, StylePropertyName propertyName) { }

	internal void WriteTimeValue(ref StyleValueHandle handle, TimeValue value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteVariable(ref StyleValueHandle handle, string variableName) { }

}

