namespace System.Xml;

internal abstract class XmlRawWriter : XmlWriter
{
	protected XmlRawWriterBase64Encoder base64Encoder; //Field offset: 0x18
	protected IXmlNamespaceResolver resolver; //Field offset: 0x20

	internal virtual IXmlNamespaceResolver NamespaceResolver
	{
		 set { } //Length: 8
	}

	internal virtual bool SupportsNamespaceDeclarationInChunks
	{
		 get { } //Length: 8
	}

	public override WriteState WriteState
	{
		 get { } //Length: 88
	}

	public override string XmlLang
	{
		 get { } //Length: 88
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 88
	}

	protected XmlRawWriter() { }

	internal virtual void Close(WriteState currentState) { }

	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	public override WriteState get_WriteState() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string LookupPrefix(string ns) { }

	internal virtual void OnRootElement(ConformanceLevel conformanceLevel) { }

	internal virtual void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	internal abstract void StartElementContent() { }

	public override void WriteAttributes(XmlReader reader, bool defattr) { }

	public override void WriteBase64(byte[] buffer, int index, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	internal virtual void WriteEndBase64() { }

	public override void WriteEndDocument() { }

	public override void WriteEndElement() { }

	internal abstract void WriteEndElement(string prefix, string localName, string ns) { }

	internal virtual void WriteEndNamespaceDeclaration() { }

	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	public override void WriteFullEndElement() { }

	internal abstract void WriteNamespaceDeclaration(string prefix, string ns) { }

	public override void WriteNode(XmlReader reader, bool defattr) { }

	internal virtual void WriteQualifiedName(string prefix, string localName, string ns) { }

	public override void WriteQualifiedName(string localName, string ns) { }

	public override void WriteRaw(string data) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteStartDocument(bool standalone) { }

	public override void WriteStartDocument() { }

	internal virtual void WriteStartNamespaceDeclaration(string prefix) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteValue(string value) { }

	public override void WriteValue(object value) { }

	public override void WriteWhitespace(string ws) { }

	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

	internal virtual void WriteXmlDeclaration(string xmldecl) { }

}

