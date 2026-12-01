namespace Newtonsoft.Json.Converters;

internal class XDocumentWrapper : XContainerWrapper, T, LckResult<RecordingData>
{

	public override List<IXmlNode> ChildNodes
	{
		 get { } //Length: 364
	}

	private XDocument Document
	{
		 get { } //Length: 120
	}

	public IXmlElement DocumentElement
	{
		 get { } //Length: 168
	}

	protected override bool HasChildNodes
	{
		 get { } //Length: 60
	}

	public XDocumentWrapper(XDocument document) { }

	public override IXmlNode AppendChild(IXmlNode newChild) { }

	public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value) { }

	public IXmlNode CreateAttribute(string name, string value) { }

	public IXmlNode CreateCDataSection(string data) { }

	public IXmlNode CreateComment(string text) { }

	public IXmlElement CreateElement(string qualifiedName, string namespaceUri) { }

	public IXmlElement CreateElement(string elementName) { }

	public IXmlNode CreateProcessingInstruction(string target, string data) { }

	public IXmlNode CreateSignificantWhitespace(string text) { }

	public IXmlNode CreateTextNode(string text) { }

	public IXmlNode CreateWhitespace(string text) { }

	public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone) { }

	public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	public override List<IXmlNode> get_ChildNodes() { }

	private XDocument get_Document() { }

	public IXmlElement get_DocumentElement() { }

	protected override bool get_HasChildNodes() { }

}

