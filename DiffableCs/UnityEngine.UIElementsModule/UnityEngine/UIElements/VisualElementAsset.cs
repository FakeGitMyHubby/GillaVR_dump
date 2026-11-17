namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class VisualElementAsset : UxmlAsset
{
	[SerializeField]
	private int m_RuleIndex; //Field offset: 0x58
	[SerializeField]
	private string[] m_Classes; //Field offset: 0x60
	[SerializeField]
	private List<string> m_StylesheetPaths; //Field offset: 0x68
	[SerializeField]
	private List<StyleSheet> m_Stylesheets; //Field offset: 0x70
	[SerializeReference]
	private UxmlSerializedData m_SerializedData; //Field offset: 0x78
	[SerializeField]
	private bool m_SkipClone; //Field offset: 0x80

	public string[] classes
	{
		 get { } //Length: 8
	}

	public bool hasStylesheetPaths
	{
		 get { } //Length: 16
	}

	public bool hasStylesheets
	{
		 get { } //Length: 16
	}

	public int ruleIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UxmlSerializedData serializedData
	{
		 get { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool skipClone
	{
		 get { } //Length: 8
	}

	public List<string> stylesheetPaths
	{
		 get { } //Length: 132
	}

	public List<StyleSheet> stylesheets
	{
		 get { } //Length: 132
	}

	public VisualElementAsset(string fullTypeName, UxmlNamespaceDefinition xmlNamespace = null) { }

	internal override bool Accepts(UxmlAsset asset, out string errorMessage) { }

	public string[] get_classes() { }

	public bool get_hasStylesheetPaths() { }

	public bool get_hasStylesheets() { }

	public int get_ruleIndex() { }

	public UxmlSerializedData get_serializedData() { }

	internal bool get_skipClone() { }

	public List<string> get_stylesheetPaths() { }

	public List<StyleSheet> get_stylesheets() { }

	private static bool IdsPathMatchesAttributeOverrideIdsPath(List<int> idsPath, List<int> attributeOverrideIdsPath, int templateId) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal virtual VisualElement Instantiate(CreationContext cc, DocumentNode parentAuthoringNode = null) { }

	private protected override void OnVisualTreeAssetChanged(VisualTreeAsset previousVta, VisualTreeAsset newVta) { }

	public void set_ruleIndex(int value) { }

	public override string ToString() { }

}

