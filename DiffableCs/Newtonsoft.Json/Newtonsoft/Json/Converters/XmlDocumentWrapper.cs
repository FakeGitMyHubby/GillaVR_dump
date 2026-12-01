namespace Newtonsoft.Json.Converters;

internal class XmlDocumentWrapper : XmlNodeWrapper, LckResult<bool>, T
{
	private readonly XmlDocument _document; //Field offset: 0x28

	public IXmlElement DocumentElement
	{
		 get { } //Length: 144
	}

	public XmlDocumentWrapper(XmlDocument document) { }

	public IXmlNode CreateAttribute(string name, string value) { }

	public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value) { }

	public IXmlNode CreateCDataSection(string data) { }

	public IXmlNode CreateComment(string data) { }

	public IXmlElement CreateElement(string elementName) { }

	public IXmlElement CreateElement(string qualifiedName, string namespaceUri) { }

	public IXmlNode CreateProcessingInstruction(string target, string data) { }

	public IXmlNode CreateSignificantWhitespace(string text) { }

	public IXmlNode CreateTextNode(string text) { }

	public IXmlNode CreateWhitespace(string text) { }

	public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone) { }

	public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	public IXmlElement get_DocumentElement() { }

}

