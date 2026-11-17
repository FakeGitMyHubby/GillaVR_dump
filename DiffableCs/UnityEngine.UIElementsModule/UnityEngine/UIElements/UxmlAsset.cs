namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal abstract class UxmlAsset : T
{
	public enum Use : int
	{
		None = null,
		Optional = null,
		Prohibited = null,
		Required = null,
	}

	[SerializeField]
	private string m_FullTypeName; //Field offset: 0x10
	[SerializeField]
	private UxmlNamespaceDefinition m_XmlNamespace; //Field offset: 0x18
	[SerializeField]
	private int m_Id; //Field offset: 0x28
	[SerializeField]
	private Flags m_Flags; //Field offset: 0x2C
	[HideInInspector]
	[SerializeReference]
	private UxmlAsset m_Parent; //Field offset: 0x30
	[SerializeReference]
	private List<UxmlAsset> m_Children; //Field offset: 0x38
	[SerializeField]
	private VisualTreeAsset m_VisualTreeAsset; //Field offset: 0x40
	[SerializeField]
	private List<UxmlNamespaceDefinition> m_NamespaceDefinitions; //Field offset: 0x48
	[SerializeField]
	protected List<UxmlProperty> m_Properties; //Field offset: 0x50

	public int childCount
	{
		 get { } //Length: 76
	}

	public string fullTypeName
	{
		 get { } //Length: 8
	}

	public bool hasAuthoringId
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	public int id
	{
		 get { } //Length: 8
		internal set { } //Length: 204
	}

	public bool isRoot
	{
		 get { } //Length: 200
	}

	public UxmlAsset Item
	{
		 get { } //Length: 88
	}

	public List<UxmlNamespaceDefinition> namespaceDefinitions
	{
		 get { } //Length: 132
	}

	public UxmlAsset parentAsset
	{
		 get { } //Length: 8
	}

	internal VisualTreeAsset visualTreeAsset
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 8
	}

	public UxmlAsset(string fullTypeName, UxmlNamespaceDefinition xmlNamespace = null) { }

	internal abstract bool Accepts(UxmlAsset asset, out string errorMessage) { }

	public void Add(UxmlAsset asset) { }

	public int get_childCount() { }

	public string get_fullTypeName() { }

	public bool get_hasAuthoringId() { }

	public int get_id() { }

	public bool get_isRoot() { }

	public UxmlAsset get_Item(int index) { }

	public List<UxmlNamespaceDefinition> get_namespaceDefinitions() { }

	public UxmlAsset get_parentAsset() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal VisualTreeAsset get_visualTreeAsset() { }

	public UxmlObjectAsset GetField(string fieldName) { }

	public int IndexOf(UxmlAsset asset) { }

	public void Insert(int index, UxmlAsset asset) { }

	private void InsertInChildren(int index, UxmlAsset asset) { }

	public bool IsAncestorOf(UxmlAsset other) { }

	private protected virtual void OnVisualTreeAssetChanged(VisualTreeAsset previousVta, VisualTreeAsset newVta) { }

	private void RemoveFromChildren(UxmlAsset child) { }

	private void RemoveFromChildren(int index) { }

	public void set_hasAuthoringId(bool value) { }

	internal void set_id(int value) { }

	public void SetAttribute(string name, string value) { }

	private void SetOrAddProperty(string propertyName, string propertyValue) { }

	private void SetParent(UxmlAsset parent) { }

	internal void SetVisualTreeAsset(VisualTreeAsset vta) { }

	internal void SetVisualTreeAssetWithOutNotify(VisualTreeAsset vta) { }

	public int SiblingIndex() { }

	public override string ToString() { }

	public bool TryGetAttributeValue(string propertyName, out string value) { }

}

