namespace System.Xml;

internal abstract class XmlBaseWriter : XmlDictionaryWriter
{
	private enum DocumentState : byte
	{
		None = null,
		Document = null,
		Epilog = null,
		End = null,
	}

	private class Element
	{
		private string prefix; //Field offset: 0x10
		private string localName; //Field offset: 0x18
		private int prefixId; //Field offset: 0x20

		public string LocalName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string Prefix
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public int PrefixId
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Element() { }

		public void Clear() { }

		public string get_LocalName() { }

		public string get_Prefix() { }

		public int get_PrefixId() { }

		public void set_LocalName(string value) { }

		public void set_Prefix(string value) { }

		public void set_PrefixId(int value) { }

	}

	private class Namespace
	{
		private string prefix; //Field offset: 0x10
		private string ns; //Field offset: 0x18
		private XmlDictionaryString xNs; //Field offset: 0x20
		private int depth; //Field offset: 0x28
		private char prefixChar; //Field offset: 0x2C

		public int Depth
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string Prefix
		{
			 get { } //Length: 8
			 set { } //Length: 92
		}

		public char PrefixChar
		{
			 get { } //Length: 8
		}

		public string Uri
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public XmlDictionaryString UriDictionaryString
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Namespace() { }

		public void Clear() { }

		public int get_Depth() { }

		public string get_Prefix() { }

		public char get_PrefixChar() { }

		public string get_Uri() { }

		public XmlDictionaryString get_UriDictionaryString() { }

		public void set_Depth(int value) { }

		public void set_Prefix(string value) { }

		public void set_Uri(string value) { }

		public void set_UriDictionaryString(XmlDictionaryString value) { }

	}

	private static BinHexEncoding binhexEncoding; //Field offset: 0x0
	private static string[] prefixes; //Field offset: 0x8
	private XmlNodeWriter writer; //Field offset: 0x18
	private NamespaceManager nsMgr; //Field offset: 0x20
	private Element[] elements; //Field offset: 0x28
	private int depth; //Field offset: 0x30
	private string attributeLocalName; //Field offset: 0x38
	private string attributeValue; //Field offset: 0x40
	private bool isXmlAttribute; //Field offset: 0x48
	private bool isXmlnsAttribute; //Field offset: 0x49
	private WriteState writeState; //Field offset: 0x4C
	private DocumentState documentState; //Field offset: 0x50
	private byte[] trailBytes; //Field offset: 0x58
	private int trailByteCount; //Field offset: 0x60
	private XmlStreamNodeWriter nodeWriter; //Field offset: 0x68
	private XmlSigningNodeWriter signingWriter; //Field offset: 0x70
	private XmlUTF8NodeWriter textFragmentWriter; //Field offset: 0x78
	private XmlNodeWriter oldWriter; //Field offset: 0x80
	private Stream oldStream; //Field offset: 0x88
	private bool inList; //Field offset: 0x90

	private static BinHexEncoding BinHexEncoding
	{
		 get { } //Length: 204
	}

	protected bool IsClosed
	{
		 get { } //Length: 16
	}

	protected bool Signing
	{
		 get { } //Length: 20
	}

	public override WriteState WriteState
	{
		 get { } //Length: 8
	}

	public override string XmlLang
	{
		 get { } //Length: 24
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 24
	}

	private static XmlBaseWriter() { }

	protected XmlBaseWriter() { }

	private void AutoComplete(WriteState writeState) { }

	public override void Close() { }

	protected void EndArray() { }

	protected void EndComment() { }

	protected void EndContent() { }

	private void EndStartElement() { }

	private void EnsureBufferBounds(byte[] buffer, int offset, int count) { }

	private Element EnterScope() { }

	private void ExitScope() { }

	private void FinishDocument() { }

	public override void Flush() { }

	private void FlushBase64() { }

	protected void FlushElement() { }

	private void FlushTrailBytes() { }

	private string GeneratePrefix(string ns, XmlDictionaryString xNs) { }

	private static BinHexEncoding get_BinHexEncoding() { }

	protected bool get_IsClosed() { }

	protected bool get_Signing() { }

	public override WriteState get_WriteState() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	private string GetQualifiedNamePrefix(string namespaceUri, XmlDictionaryString xNs) { }

	private bool IsWhitespace(char ch) { }

	public override string LookupPrefix(string ns) { }

	protected void SetOutput(XmlStreamNodeWriter writer) { }

	protected void StartArray(int count) { }

	private void StartAttribute(ref string prefix, string localName, string ns, XmlDictionaryString xNs) { }

	protected void StartComment() { }

	protected void StartContent(char ch) { }

	protected void StartContent(string s) { }

	protected void StartContent(char[] chars, int offset, int count) { }

	protected void StartContent() { }

	private void StartElement(ref string prefix, string localName, string ns, XmlDictionaryString xNs) { }

	protected void ThrowClosed() { }

	private void VerifyWhitespace(char ch) { }

	private void VerifyWhitespace(string s) { }

	private void VerifyWhitespace(char[] chars, int offset, int count) { }

	private void WriteAttributeText(string value) { }

	public override void WriteBase64(byte[] buffer, int offset, int count) { }

	public override void WriteBinHex(byte[] buffer, int offset, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] chars, int offset, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public override void WriteEndAttribute() { }

	public override void WriteEndDocument() { }

	public override void WriteEndElement() { }

	public override void WriteEntityRef(string name) { }

	public override void WriteFullEndElement() { }

	protected void WritePrimitiveValue(object value) { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteQualifiedName(XmlDictionaryString localName, XmlDictionaryString namespaceUri) { }

	public override void WriteQualifiedName(string localName, string namespaceUri) { }

	public override void WriteRaw(string value) { }

	public override void WriteRaw(char[] chars, int offset, int count) { }

	public override void WriteStartAttribute(string prefix, string localName, string namespaceUri) { }

	public override void WriteStartAttribute(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri) { }

	public override void WriteStartDocument() { }

	public override void WriteStartDocument(bool standalone) { }

	public override void WriteStartElement(string prefix, string localName, string namespaceUri) { }

	public override void WriteStartElement(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri) { }

	public override void WriteString(string value) { }

	public override void WriteString(XmlDictionaryString value) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteValue(object value) { }

	private void WriteValue(Array array) { }

	private void WriteValue(object[] array) { }

	public override void WriteValue(TimeSpan value) { }

	public override void WriteValue(Guid value) { }

	public override void WriteValue(XmlDictionaryString value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(float value) { }

	public override void WriteValue(decimal value) { }

	public override void WriteValue(bool value) { }

	private void WriteValue(ulong value) { }

	public override void WriteValue(long value) { }

	public override void WriteValue(int value) { }

	public override void WriteValue(string value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteValue(UniqueId value) { }

	public override void WriteWhitespace(string whitespace) { }

	public override void WriteXmlnsAttribute(string prefix, XmlDictionaryString ns) { }

	public override void WriteXmlnsAttribute(string prefix, string ns) { }

}

