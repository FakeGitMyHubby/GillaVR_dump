namespace System.Xml;

public class XmlDocument : XmlNode
{
	internal static EmptyEnumerator EmptyEnumerator; //Field offset: 0x0
	internal static IXmlSchemaInfo NotKnownSchemaInfo; //Field offset: 0x8
	internal static IXmlSchemaInfo ValidSchemaInfo; //Field offset: 0x10
	internal static IXmlSchemaInfo InvalidSchemaInfo; //Field offset: 0x18
	private XmlImplementation implementation; //Field offset: 0x18
	private DomNameTable domNameTable; //Field offset: 0x20
	private XmlLinkedNode lastChild; //Field offset: 0x28
	private XmlNamedNodeMap entities; //Field offset: 0x30
	private Hashtable htElementIdMap; //Field offset: 0x38
	private Hashtable htElementIDAttrDecl; //Field offset: 0x40
	private SchemaInfo schemaInfo; //Field offset: 0x48
	private XmlSchemaSet schemas; //Field offset: 0x50
	private bool reportValidity; //Field offset: 0x58
	private bool actualLoadingStatus; //Field offset: 0x59
	private XmlNodeChangedEventHandler onNodeInsertingDelegate; //Field offset: 0x60
	private XmlNodeChangedEventHandler onNodeInsertedDelegate; //Field offset: 0x68
	private XmlNodeChangedEventHandler onNodeRemovingDelegate; //Field offset: 0x70
	private XmlNodeChangedEventHandler onNodeRemovedDelegate; //Field offset: 0x78
	private XmlNodeChangedEventHandler onNodeChangingDelegate; //Field offset: 0x80
	private XmlNodeChangedEventHandler onNodeChangedDelegate; //Field offset: 0x88
	internal bool fEntRefNodesPresent; //Field offset: 0x90
	internal bool fCDataNodesPresent; //Field offset: 0x91
	private bool preserveWhitespace; //Field offset: 0x92
	private bool isLoading; //Field offset: 0x93
	internal string strDocumentName; //Field offset: 0x98
	internal string strDocumentFragmentName; //Field offset: 0xA0
	internal string strCommentName; //Field offset: 0xA8
	internal string strTextName; //Field offset: 0xB0
	internal string strCDataSectionName; //Field offset: 0xB8
	internal string strEntityName; //Field offset: 0xC0
	internal string strID; //Field offset: 0xC8
	internal string strXmlns; //Field offset: 0xD0
	internal string strXml; //Field offset: 0xD8
	internal string strSpace; //Field offset: 0xE0
	internal string strLang; //Field offset: 0xE8
	internal string strEmpty; //Field offset: 0xF0
	internal string strNonSignificantWhitespaceName; //Field offset: 0xF8
	internal string strSignificantWhitespaceName; //Field offset: 0x100
	internal string strReservedXmlns; //Field offset: 0x108
	internal string strReservedXml; //Field offset: 0x110
	internal string baseURI; //Field offset: 0x118
	private XmlResolver resolver; //Field offset: 0x120
	internal bool bSetResolver; //Field offset: 0x128
	internal object objLock; //Field offset: 0x130
	private XmlAttribute namespaceXml; //Field offset: 0x138

	internal bool ActualLoadingStatus
	{
		 get { } //Length: 8
	}

	public override string BaseURI
	{
		 get { } //Length: 8
	}

	internal bool CanReportValidity
	{
		 get { } //Length: 8
	}

	internal virtual XmlDeclaration Declaration
	{
		 get { } //Length: 164
	}

	public XmlElement DocumentElement
	{
		 get { } //Length: 140
	}

	public virtual XmlDocumentType DocumentType
	{
		 get { } //Length: 140
	}

	internal SchemaInfo DtdSchemaInfo
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string Encoding
	{
		 get { } //Length: 36
	}

	internal XmlNamedNodeMap Entities
	{
		 get { } //Length: 132
		 set { } //Length: 8
	}

	internal bool HasEntityReferences
	{
		 get { } //Length: 8
	}

	internal bool HasSetResolver
	{
		 get { } //Length: 8
	}

	public XmlImplementation Implementation
	{
		 get { } //Length: 8
	}

	public override string InnerText
	{
		 set { } //Length: 88
	}

	public override string InnerXml
	{
		 set { } //Length: 16
	}

	internal override bool IsContainer
	{
		 get { } //Length: 8
	}

	internal bool IsLoading
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	internal override XmlLinkedNode LastNode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override string LocalName
	{
		 get { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	internal XmlAttribute NamespaceXml
	{
		 get { } //Length: 172
	}

	public XmlNameTable NameTable
	{
		 get { } //Length: 24
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public override XmlDocument OwnerDocument
	{
		 get { } //Length: 8
	}

	public override XmlNode ParentNode
	{
		 get { } //Length: 8
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 332
	}

	public XmlSchemaSet Schemas
	{
		 set { } //Length: 8
	}

	internal string Standalone
	{
		 get { } //Length: 36
	}

	internal string Version
	{
		 get { } //Length: 36
	}

	public virtual XmlResolver XmlResolver
	{
		 set { } //Length: 408
	}

	internal override XPathNodeType XPNodeType
	{
		 get { } //Length: 8
	}

	private static XmlDocument() { }

	protected internal XmlDocument(XmlImplementation imp) { }

	public XmlDocument() { }

	public XmlDocument(XmlNameTable nt) { }

	internal XmlName AddAttrXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	internal void AddDefaultAttributes(XmlElement elem) { }

	internal void AddElementWithId(string id, XmlElement elem) { }

	internal bool AddIdInfo(XmlName eleName, XmlName attrName) { }

	internal XmlName AddXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	internal override void AfterEvent(XmlNodeChangedEventArgs args) { }

	internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	internal override void BeforeEvent(XmlNodeChangedEventArgs args) { }

	internal override bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	internal override bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	internal static void CheckName(string name) { }

	public override XmlNode CloneNode(bool deep) { }

	public virtual XmlAttribute CreateAttribute(string prefix, string localName, string namespaceURI) { }

	public XmlAttribute CreateAttribute(string qualifiedName, string namespaceURI) { }

	public XmlAttribute CreateAttribute(string name) { }

	public virtual XmlCDataSection CreateCDataSection(string data) { }

	public virtual XmlComment CreateComment(string data) { }

	protected internal virtual XmlAttribute CreateDefaultAttribute(string prefix, string localName, string namespaceURI) { }

	public virtual XmlDocumentFragment CreateDocumentFragment() { }

	public virtual XmlDocumentType CreateDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	public virtual XmlElement CreateElement(string prefix, string localName, string namespaceURI) { }

	public XmlElement CreateElement(string name) { }

	public XmlElement CreateElement(string qualifiedName, string namespaceURI) { }

	public virtual XmlEntityReference CreateEntityReference(string name) { }

	protected internal virtual XPathNavigator CreateNavigator(XmlNode node) { }

	public override XPathNavigator CreateNavigator() { }

	public virtual XmlProcessingInstruction CreateProcessingInstruction(string target, string data) { }

	public virtual XmlSignificantWhitespace CreateSignificantWhitespace(string text) { }

	public virtual XmlText CreateTextNode(string text) { }

	public virtual XmlWhitespace CreateWhitespace(string text) { }

	public virtual XmlDeclaration CreateXmlDeclaration(string version, string encoding, string standalone) { }

	internal bool get_ActualLoadingStatus() { }

	public override string get_BaseURI() { }

	internal bool get_CanReportValidity() { }

	internal virtual XmlDeclaration get_Declaration() { }

	public XmlElement get_DocumentElement() { }

	public virtual XmlDocumentType get_DocumentType() { }

	internal SchemaInfo get_DtdSchemaInfo() { }

	internal string get_Encoding() { }

	internal XmlNamedNodeMap get_Entities() { }

	internal bool get_HasEntityReferences() { }

	internal bool get_HasSetResolver() { }

	public XmlImplementation get_Implementation() { }

	internal override bool get_IsContainer() { }

	internal bool get_IsLoading() { }

	public override bool get_IsReadOnly() { }

	internal override XmlLinkedNode get_LastNode() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	internal XmlAttribute get_NamespaceXml() { }

	public XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override XmlDocument get_OwnerDocument() { }

	public override XmlNode get_ParentNode() { }

	public override IXmlSchemaInfo get_SchemaInfo() { }

	internal string get_Standalone() { }

	internal string get_Version() { }

	internal override XPathNodeType get_XPNodeType() { }

	internal XmlAttribute GetDefaultAttribute(XmlElement elem, string attrPrefix, string attrLocalname, string attrNamespaceURI) { }

	private WeakReference GetElement(ArrayList elementList, XmlElement elem) { }

	internal XmlEntity GetEntityNode(string name) { }

	internal override XmlNodeChangedEventArgs GetEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action) { }

	internal XmlName GetIDInfoByElement(XmlName eleName) { }

	private XmlName GetIDInfoByElement_(XmlName eleName) { }

	internal XmlNodeChangedEventArgs GetInsertEventArgsForLoad(XmlNode node, XmlNode newParent) { }

	internal XmlResolver GetResolver() { }

	private SchemaElementDecl GetSchemaElementDecl(XmlElement elem) { }

	internal XmlName GetXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	private bool HasNodeTypeInNextSiblings(XmlNodeType nt, XmlNode refNode) { }

	private bool HasNodeTypeInPrevSiblings(XmlNodeType nt, XmlNode refNode) { }

	private void ImportAttributes(XmlNode fromElem, XmlNode toElem) { }

	private void ImportChildren(XmlNode fromNode, XmlNode toNode, bool deep) { }

	private XmlNode ImportNodeInternal(XmlNode node, bool deep) { }

	internal static bool IsTextNode(XmlNodeType nt) { }

	internal override bool IsValidChildType(XmlNodeType type) { }

	public virtual void Load(XmlReader reader) { }

	public virtual void LoadXml(string xml) { }

	private XmlNode NormalizeText(XmlNode n) { }

	private XmlAttribute PrepareDefaultAttribute(SchemaAttDef attdef, string attrPrefix, string attrLocalname, string attrNamespaceURI) { }

	public virtual XmlNode ReadNode(XmlReader reader) { }

	internal void RemoveElementWithId(string id, XmlElement elem) { }

	public virtual void Save(XmlWriter w) { }

	internal void set_DtdSchemaInfo(SchemaInfo value) { }

	internal void set_Entities(XmlNamedNodeMap value) { }

	public override void set_InnerText(string value) { }

	public override void set_InnerXml(string value) { }

	internal void set_IsLoading(bool value) { }

	internal override void set_LastNode(XmlLinkedNode value) { }

	public void set_Schemas(XmlSchemaSet value) { }

	public virtual void set_XmlResolver(XmlResolver value) { }

	internal void SetBaseURI(string inBaseURI) { }

	internal void SetDefaultNamespace(string prefix, string localName, ref string namespaceURI) { }

	private XmlTextReader SetupReader(XmlTextReader tr) { }

	public override void WriteContentTo(XmlWriter xw) { }

	public override void WriteTo(XmlWriter w) { }

}

