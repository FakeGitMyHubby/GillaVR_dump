namespace System.Xml;

internal class QueryOutputWriter : XmlRawWriter
{
	private XmlRawWriter wrapped; //Field offset: 0x28
	private bool inCDataSection; //Field offset: 0x30
	private Dictionary<XmlQualifiedName, int> lookupCDataElems; //Field offset: 0x38
	private BitStack bitsCData; //Field offset: 0x40
	private XmlQualifiedName qnameCData; //Field offset: 0x48
	private bool outputDocType; //Field offset: 0x50
	private bool checkWellFormedDoc; //Field offset: 0x51
	private bool hasDocElem; //Field offset: 0x52
	private bool inAttr; //Field offset: 0x53
	private string systemId; //Field offset: 0x58
	private string publicId; //Field offset: 0x60
	private int depth; //Field offset: 0x68

	internal override IXmlNamespaceResolver NamespaceResolver
	{
		 set { } //Length: 68
	}

	internal override bool SupportsNamespaceDeclarationInChunks
	{
		 get { } //Length: 32
	}

	public QueryOutputWriter(XmlRawWriter writer, XmlWriterSettings settings) { }

	public override void Close() { }

	private void EndCDataSection() { }

	public override void Flush() { }

	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	internal override void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	private bool StartCDataSection() { }

	internal override void StartElementContent() { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public override void WriteEndAttribute() { }

	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	internal override void WriteEndNamespaceDeclaration() { }

	public override void WriteEntityRef(string name) { }

	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteRaw(string data) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	internal override void WriteStartNamespaceDeclaration(string prefix) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteWhitespace(string ws) { }

	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	internal override void WriteXmlDeclaration(string xmldecl) { }

}

