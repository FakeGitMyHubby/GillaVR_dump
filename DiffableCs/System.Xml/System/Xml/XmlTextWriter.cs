namespace System.Xml;

[EditorBrowsable(1)]
public class XmlTextWriter : XmlWriter
{
	private struct Namespace
	{
		internal string prefix; //Field offset: 0x0
		internal string ns; //Field offset: 0x8
		internal bool declared; //Field offset: 0x10
		internal int prevNsIndex; //Field offset: 0x14

		internal void Set(string prefix, string ns, bool declared) { }

	}

	private enum NamespaceState : int
	{
		Uninitialized = null,
		NotDeclaredButInScope = null,
		DeclaredButNotWrittenOut = null,
		DeclaredAndWrittenOut = null,
	}

	internal delegate OnDefaultAttributeUseDelegate
	{

		public OnDefaultAttributeUseDelegate(object object, nint method) { }

		public virtual void Invoke(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader) { }

	}

	private enum SpecialAttr : int
	{
		None = null,
		XmlSpace = null,
		XmlLang = null,
		XmlNs = null,
	}

	private enum State : int
	{
		Start = null,
		Prolog = null,
		PostDTD = null,
		Element = null,
		Attribute = null,
		Content = null,
		AttrOnly = null,
		Epilog = null,
		Error = null,
		Closed = null,
	}

	private struct TagInfo
	{
		internal string name; //Field offset: 0x0
		internal string prefix; //Field offset: 0x8
		internal string defaultNs; //Field offset: 0x10
		internal NamespaceState defaultNsState; //Field offset: 0x18
		internal XmlSpace xmlSpace; //Field offset: 0x1C
		internal string xmlLang; //Field offset: 0x20
		internal int prevNsTop; //Field offset: 0x28
		internal int prefixCount; //Field offset: 0x2C
		internal bool mixed; //Field offset: 0x30

		internal void Init(int nsTop) { }

	}

	private static string[] stateName; //Field offset: 0x0
	private static string[] tokenName; //Field offset: 0x8
	private static readonly State[] stateTableDefault; //Field offset: 0x10
	private static readonly State[] stateTableDocument; //Field offset: 0x18
	private TextWriter textWriter; //Field offset: 0x18
	private XmlTextEncoder xmlEncoder; //Field offset: 0x20
	private Encoding encoding; //Field offset: 0x28
	private Formatting formatting; //Field offset: 0x30
	private bool indented; //Field offset: 0x34
	private int indentation; //Field offset: 0x38
	private char indentChar; //Field offset: 0x3C
	private TagInfo[] stack; //Field offset: 0x40
	private int top; //Field offset: 0x48
	private State[] stateTable; //Field offset: 0x50
	private State currentState; //Field offset: 0x58
	private Token lastToken; //Field offset: 0x5C
	private XmlTextWriterBase64Encoder base64Encoder; //Field offset: 0x60
	private char quoteChar; //Field offset: 0x68
	private char curQuoteChar; //Field offset: 0x6A
	private bool namespaces; //Field offset: 0x6C
	private SpecialAttr specialAttr; //Field offset: 0x70
	private string prefixForXmlNs; //Field offset: 0x78
	private bool flush; //Field offset: 0x80
	private Namespace[] nsStack; //Field offset: 0x88
	private int nsTop; //Field offset: 0x90
	private Dictionary<string, int> nsHashtable; //Field offset: 0x98
	private bool useNsHashtable; //Field offset: 0xA0
	private XmlCharType xmlCharType; //Field offset: 0xA8

	public Stream BaseStream
	{
		 get { } //Length: 140
	}

	public Formatting Formatting
	{
		 set { } //Length: 20
	}

	public bool Namespaces
	{
		 set { } //Length: 108
	}

	public char QuoteChar
	{
		 set { } //Length: 140
	}

	public override WriteState WriteState
	{
		 get { } //Length: 36
	}

	public override string XmlLang
	{
		 get { } //Length: 84
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 84
	}

	private static XmlTextWriter() { }

	public XmlTextWriter(TextWriter w) { }

	internal XmlTextWriter() { }

	public XmlTextWriter(Stream w, Encoding encoding) { }

	public XmlTextWriter(string filename, Encoding encoding) { }

	private void AddNamespace(string prefix, string ns, bool declared) { }

	private void AddToNamespaceHashtable(int namespaceIndex) { }

	private void AutoComplete(Token token) { }

	private void AutoCompleteAll() { }

	public override void Close() { }

	private string FindPrefix(string ns) { }

	public override void Flush() { }

	private void FlushEncoders() { }

	private string GeneratePrefix() { }

	public Stream get_BaseStream() { }

	public override WriteState get_WriteState() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	private void HandleSpecialAttribute() { }

	private void Indent(bool beforeEndElement) { }

	private void InternalWriteEndElement(bool longFormat) { }

	private void InternalWriteName(string name, bool isNCName) { }

	private void InternalWriteProcessingInstruction(string name, string text) { }

	private int LookupNamespace(string prefix) { }

	private int LookupNamespaceInCurrentScope(string prefix) { }

	public override string LookupPrefix(string ns) { }

	private void PopNamespaces(int indexFrom, int indexTo) { }

	private void PushNamespace(string prefix, string ns, bool declared) { }

	private void PushStack() { }

	public void set_Formatting(Formatting value) { }

	public void set_Namespaces(bool value) { }

	public void set_QuoteChar(char value) { }

	private void StartDocument(int standalone) { }

	private void ValidateName(string name, bool isNCName) { }

	private void VerifyPrefixXml(string prefix, string ns) { }

	public override void WriteBase64(byte[] buffer, int index, int count) { }

	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public override void WriteEndAttribute() { }

	private void WriteEndAttributeQuote() { }

	public override void WriteEndDocument() { }

	public override void WriteEndElement() { }

	private void WriteEndStartTag(bool empty) { }

	public override void WriteEntityRef(string name) { }

	public override void WriteFullEndElement() { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteQualifiedName(string localName, string ns) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteRaw(string data) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartDocument(bool standalone) { }

	public override void WriteStartDocument() { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteWhitespace(string ws) { }

}

