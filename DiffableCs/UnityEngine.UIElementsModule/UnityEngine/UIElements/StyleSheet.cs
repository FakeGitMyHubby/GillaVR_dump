namespace UnityEngine.UIElements;

public class StyleSheet : ScriptableObject
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<StyleSelectorPart, string> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__11_0(StyleSelectorPart p) { }

	}

	internal struct ImportStruct
	{
		public StyleSheet styleSheet; //Field offset: 0x0
		public string[] mediaQueries; //Field offset: 0x8

	}

	internal enum RebuildOptions : int
	{
		None = null,
		Synchronous = null,
	}

	private bool m_RequiresRebuild; //Field offset: 0x18
	private bool m_ImportedWithErrors; //Field offset: 0x19
	private bool m_ImportedWithWarnings; //Field offset: 0x1A
	private StyleRule[] m_Rules; //Field offset: 0x20
	internal ResourcePath[] resourcePaths; //Field offset: 0x28
	internal float[] floats; //Field offset: 0x30
	internal Dimension[] dimensions; //Field offset: 0x38
	internal Color[] colors; //Field offset: 0x40
	internal string[] strings; //Field offset: 0x48
	internal Object[] assets; //Field offset: 0x50
	internal ImportStruct[] imports; //Field offset: 0x58
	private List<StyleSheet> m_FlattenedImportedStyleSheets; //Field offset: 0x60
	private int m_ContentHash; //Field offset: 0x68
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

	internal bool isDefaultStyleSheet
	{
		 get { } //Length: 8
		 set { } //Length: 372
	}

	internal StyleRule[] rules
	{
		 get { } //Length: 8
	}

	internal Dictionary<string, StyleComplexSelector>[] tables
	{
		 get { } //Length: 632
	}

	public StyleSheet() { }

	internal void AddImportAtIndex(int index, ImportStruct import) { }

	internal StyleRule AddRule(string selector) { }

	internal StyleRule AddRule() { }

	internal StyleRule AddRuleAtIndex(int index, string selector) { }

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

	internal List<StyleSheet> get_flattenedRecursiveImports() { }

	public bool get_importedWithErrors() { }

	public bool get_importedWithWarnings() { }

	internal bool get_isDefaultStyleSheet() { }

	internal StyleRule[] get_rules() { }

	internal Dictionary<string, StyleComplexSelector>[] get_tables() { }

	internal StyleSheet GetStyleSheetImportAtIndex(int index) { }

	private int InsertValueInArray(ref T[] array, int index, T value) { }

	private void MarkAsChanged() { }

	internal virtual void OnEnable() { }

	internal Angle ReadAngle(StyleValueHandle handle) { }

	internal Object ReadAssetReference(StyleValueHandle handle) { }

	internal Color ReadColor(StyleValueHandle handle) { }

	internal Dimension ReadDimension(StyleValueHandle handle) { }

	internal string ReadEnum(StyleValueHandle handle) { }

	internal T ReadEnum(StyleValueHandle handle) { }

	internal float ReadFloat(StyleValueHandle handle) { }

	internal StyleValueFunction ReadFunction(StyleValueHandle handle) { }

	internal string ReadFunctionName(StyleValueHandle handle) { }

	internal StyleValueKeyword ReadKeyword(StyleValueHandle handle) { }

	internal Length ReadLength(StyleValueHandle handle) { }

	internal string ReadMissingAssetReferenceUrl(StyleValueHandle handle) { }

	internal Ratio ReadRatio(StyleValueHandle handle) { }

	internal ResolvedResourcePath ReadResourcePath(StyleValueHandle handle) { }

	internal ScalableImage ReadScalableImage(StyleValueHandle handle) { }

	internal string ReadString(StyleValueHandle handle) { }

	internal StylePropertyName ReadStylePropertyName(StyleValueHandle handle) { }

	internal TimeValue ReadTimeValue(StyleValueHandle handle) { }

	internal string ReadVariable(StyleValueHandle handle) { }

	internal void RebuildIfNecessary() { }

	internal void RemoveImport(int index) { }

	internal bool RemoveRule(StyleRule rule) { }

	internal void RemoveRule(int ruleIndex) { }

	internal void RequestRebuild(RebuildOptions options = null) { }

	public void set_contentHash(int value) { }

	internal void set_importedWithErrors(bool value) { }

	internal void set_importedWithWarnings(bool value) { }

	internal void set_isDefaultStyleSheet(bool value) { }

	internal void SetRules(StyleRule[] newRules) { }

	internal void SetStyleSheetImportAtIndex(int index, StyleSheet styleSheet) { }

	internal void SetupReferences() { }

	private bool TryCheckAccess(T[] list, StyleValueType type, StyleValueHandle handle, out T value) { }

	internal bool TryReadAngle(StyleValueHandle handle, out Angle value) { }

	internal bool TryReadAssetReference(StyleValueHandle handle, out Object value) { }

	internal bool TryReadColor(StyleValueHandle handle, out Color value) { }

	internal bool TryReadDimension(StyleValueHandle handle, out Dimension value) { }

	internal bool TryReadEnum(StyleValueHandle handle, out T value) { }

	internal bool TryReadEnum(StyleValueHandle handle, out string value) { }

	internal bool TryReadFloat(StyleValueHandle handle, out float value) { }

	internal bool TryReadFunction(StyleValueHandle handle, out StyleValueFunction value) { }

	internal bool TryReadKeyword(StyleValueHandle handle, out StyleValueKeyword value) { }

	internal bool TryReadLength(StyleValueHandle handle, out Length value) { }

	internal bool TryReadMissingAssetReferenceUrl(StyleValueHandle handle, out string value) { }

	internal bool TryReadRatio(StyleValueHandle handle, out Ratio ratio) { }

	internal bool TryReadResourcePath(StyleValueHandle handle, out ResolvedResourcePath value) { }

	internal bool TryReadScalableImage(StyleValueHandle handle, out ScalableImage value) { }

	internal bool TryReadString(StyleValueHandle handle, out string value) { }

	internal bool TryReadStylePropertyName(StyleValueHandle handle, out StylePropertyName value) { }

	internal bool TryReadTimeValue(StyleValueHandle handle, out TimeValue value) { }

	internal bool TryReadVariable(StyleValueHandle handle, out string value) { }

	internal void WriteAngle(ref StyleValueHandle handle, Angle value) { }

	internal void WriteAssetReference(ref StyleValueHandle handle, Object value) { }

	internal void WriteColor(ref StyleValueHandle handle, Color color) { }

	internal void WriteCommaSeparator(ref StyleValueHandle handle) { }

	internal void WriteDimension(ref StyleValueHandle handle, Dimension dimension) { }

	internal void WriteEnum(ref StyleValueHandle handle, TEnum value) { }

	internal void WriteEnumAsString(ref StyleValueHandle handle, string valueStr) { }

	internal void WriteFloat(ref StyleValueHandle handle, float value) { }

	internal void WriteFunction(ref StyleValueHandle handle, StyleValueFunction function) { }

	internal void WriteKeyword(ref StyleValueHandle handle, StyleValueKeyword value) { }

	internal void WriteLength(ref StyleValueHandle handle, Length value) { }

	internal void WriteMissingAssetReferenceUrl(ref StyleValueHandle handle, string assetReference) { }

	internal void WriteRatio(ref StyleValueHandle handle, Ratio value) { }

	internal void WriteResourcePath(ref StyleValueHandle handle, ResolvedResourcePath resolvedResource) { }

	internal void WriteScalableImage(ref StyleValueHandle handle, ScalableImage scalableImage) { }

	internal void WriteString(ref StyleValueHandle handle, string value) { }

	internal void WriteStylePropertyName(ref StyleValueHandle handle, StylePropertyName propertyName) { }

	internal void WriteTimeValue(ref StyleValueHandle handle, TimeValue value) { }

	internal void WriteVariable(ref StyleValueHandle handle, string variableName) { }

}

