namespace System.Xml;

internal class XmlWellFormedWriter : XmlWriter
{
	private struct AttrName
	{
		internal string prefix; //Field offset: 0x0
		internal string namespaceUri; //Field offset: 0x8
		internal string localName; //Field offset: 0x10
		internal int prev; //Field offset: 0x18

		internal bool IsDuplicate(string prefix, string localName, string namespaceUri) { }

		internal void Set(string prefix, string localName, string namespaceUri) { }

	}

	private class BufferChunk
	{
		internal char[] buffer; //Field offset: 0x10
		internal int index; //Field offset: 0x18
		internal int count; //Field offset: 0x1C

		internal BufferChunk(char[] buffer, int index, int count) { }

	}

	private struct ElementScope
	{
		internal int prevNSTop; //Field offset: 0x0
		internal string prefix; //Field offset: 0x8
		internal string localName; //Field offset: 0x10
		internal string namespaceUri; //Field offset: 0x18
		internal XmlSpace xmlSpace; //Field offset: 0x20
		internal string xmlLang; //Field offset: 0x28

		internal void Set(string prefix, string localName, string namespaceUri, int prevNSTop) { }

		internal void WriteEndElement(XmlRawWriter rawWriter) { }

		internal void WriteFullEndElement(XmlRawWriter rawWriter) { }

	}

	private struct Namespace
	{
		internal string prefix; //Field offset: 0x0
		internal string namespaceUri; //Field offset: 0x8
		internal NamespaceKind kind; //Field offset: 0x10
		internal int prevNsIndex; //Field offset: 0x14

		internal void Set(string prefix, string namespaceUri, NamespaceKind kind) { }

		internal void WriteDecl(XmlWriter writer, XmlRawWriter rawWriter) { }

	}

	private enum NamespaceKind : int
	{
		Written = null,
		NeedToWrite = null,
		Implied = null,
		Special = null,
	}

	private class NamespaceResolverProxy : IList<UICharInfo>
	{
		private XmlWellFormedWriter wfWriter; //Field offset: 0x10

		internal NamespaceResolverProxy(XmlWellFormedWriter wfWriter) { }

		private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

		private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

		private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	}

	private enum SpecialAttribute : int
	{
		No = null,
		DefaultXmlns = null,
		PrefixedXmlns = null,
		XmlSpace = null,
		XmlLang = null,
	}

	private enum State : int
	{
		Start = null,
		TopLevel = null,
		Document = null,
		Element = null,
		Content = null,
		B64Content = null,
		B64Attribute = null,
		AfterRootEle = null,
		Attribute = null,
		SpecialAttr = null,
		EndDocument = null,
		RootLevelAttr = null,
		RootLevelSpecAttr = null,
		RootLevelB64Attr = null,
		AfterRootLevelAttr = null,
		Closed = null,
		Error = null,
		StartContent = null,
		StartContentEle = null,
		StartContentB64 = null,
		StartDoc = null,
		StartDocEle = null,
		EndAttrSEle = null,
		EndAttrEEle = null,
		EndAttrSCont = null,
		EndAttrSAttr = null,
		PostB64Cont = null,
		PostB64Attr = null,
		PostB64RootAttr = null,
		StartFragEle = null,
		StartFragCont = null,
		StartFragB64 = null,
		StartRootLevelAttr = null,
	}

	private enum Token : int
	{
		StartDocument = null,
		EndDocument = null,
		PI = null,
		Comment = null,
		Dtd = null,
		StartElement = null,
		EndElement = null,
		StartAttribute = null,
		EndAttribute = null,
		Text = null,
		CData = null,
		AtomicValue = null,
		Base64 = null,
		RawData = null,
		Whitespace = null,
	}

	internal static readonly string[] stateName; //Field offset: 0x0
	internal static readonly string[] tokenName; //Field offset: 0x8
	private static WriteState[] state2WriteState; //Field offset: 0x10
	private static readonly State[] StateTableDocument; //Field offset: 0x18
	private static readonly State[] StateTableAuto; //Field offset: 0x20
	private XmlWriter writer; //Field offset: 0x18
	private XmlRawWriter rawWriter; //Field offset: 0x20
	private IXmlNamespaceResolver predefinedNamespaces; //Field offset: 0x28
	private Namespace[] nsStack; //Field offset: 0x30
	private int nsTop; //Field offset: 0x38
	private Dictionary<string, int> nsHashtable; //Field offset: 0x40
	private bool useNsHashtable; //Field offset: 0x48
	private ElementScope[] elemScopeStack; //Field offset: 0x50
	private int elemTop; //Field offset: 0x58
	private AttrName[] attrStack; //Field offset: 0x60
	private int attrCount; //Field offset: 0x68
	private Dictionary<string, int> attrHashTable; //Field offset: 0x70
	private SpecialAttribute specAttr; //Field offset: 0x78
	private AttributeValueCache attrValueCache; //Field offset: 0x80
	private string curDeclPrefix; //Field offset: 0x88
	private State[] stateTable; //Field offset: 0x90
	private State currentState; //Field offset: 0x98
	private bool checkCharacters; //Field offset: 0x9C
	private bool omitDuplNamespaces; //Field offset: 0x9D
	private bool writeEndDocumentOnClose; //Field offset: 0x9E
	private ConformanceLevel conformanceLevel; //Field offset: 0xA0
	private bool dtdWritten; //Field offset: 0xA4
	private bool xmlDeclFollows; //Field offset: 0xA5
	private XmlCharType xmlCharType; //Field offset: 0xA8
	private SecureStringHasher hasher; //Field offset: 0xB0

	private bool InBase64
	{
		 get { } //Length: 28
	}

	private bool IsClosedOrErrorState
	{
		 get { } //Length: 16
	}

	internal XmlRawWriter RawWriter
	{
		 get { } //Length: 8
	}

	private bool SaveAttrValue
	{
		 get { } //Length: 16
	}

	public override WriteState WriteState
	{
		 get { } //Length: 148
	}

	public override string XmlLang
	{
		 get { } //Length: 116
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 120
	}

	private static XmlWellFormedWriter() { }

	internal XmlWellFormedWriter(XmlWriter writer, XmlWriterSettings settings) { }

	private void AddAttribute(string prefix, string localName, string namespaceName) { }

	private void AddNamespace(string prefix, string ns, NamespaceKind kind) { }

	private void AddToAttrHashTable(int attributeIndex) { }

	private void AddToNamespaceHashtable(int namespaceIndex) { }

	private void AdvanceState(Token token) { }

	private void CheckNCName(string ncname) { }

	public override void Close() { }

	private static XmlException DupAttrException(string prefix, string localName) { }

	public override void Flush() { }

	private string GeneratePrefix() { }

	private bool get_InBase64() { }

	private bool get_IsClosedOrErrorState() { }

	internal XmlRawWriter get_RawWriter() { }

	private bool get_SaveAttrValue() { }

	public override WriteState get_WriteState() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	private static string GetStateName(State state) { }

	private static Exception InvalidCharsException(string name, int badCharIndex) { }

	private string LookupLocalNamespace(string prefix) { }

	internal string LookupNamespace(string prefix) { }

	private int LookupNamespaceIndex(string prefix) { }

	public override string LookupPrefix(string ns) { }

	private void PopNamespaces(int indexFrom, int indexTo) { }

	private bool PushNamespaceExplicit(string prefix, string ns) { }

	private void PushNamespaceImplicit(string prefix, string ns) { }

	private void SetSpecialAttribute(SpecialAttribute special) { }

	private void StartElementContent() { }

	private void StartFragment() { }

	private void ThrowInvalidStateTransition(Token token, State currentState) { }

	public override void WriteBase64(byte[] buffer, int index, int count) { }

	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public override void WriteEndAttribute() { }

	public override void WriteEndDocument() { }

	public override void WriteEndElement() { }

	public override void WriteEntityRef(string name) { }

	public override void WriteFullEndElement() { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteQualifiedName(string localName, string ns) { }

	public override void WriteRaw(string data) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteStartAttribute(string prefix, string localName, string namespaceName) { }

	public override void WriteStartDocument(bool standalone) { }

	public override void WriteStartDocument() { }

	private void WriteStartDocumentImpl(XmlStandalone standalone) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteValue(decimal value) { }

	public override void WriteValue(string value) { }

	public override void WriteValue(long value) { }

	public override void WriteValue(int value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteValue(bool value) { }

	public override void WriteValue(object value) { }

	public override void WriteValue(float value) { }

	public override void WriteWhitespace(string ws) { }

}

