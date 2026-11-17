namespace System.Xml;

internal class TextUtf8RawTextWriter : XmlUtf8RawTextWriter
{

	internal override bool SupportsNamespaceDeclarationInChunks
	{
		 get { } //Length: 8
	}

	public TextUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) { }

	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	internal override void StartElementContent() { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public override void WriteEndAttribute() { }

	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	public override void WriteEntityRef(string name) { }

	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteRaw(string data) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	public override void WriteString(string textBlock) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteWhitespace(string ws) { }

	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	internal override void WriteXmlDeclaration(string xmldecl) { }

}

