namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class XDocumentWrapper : XContainerWrapper, DeferredArray<SerializedCommand>, T
{

	public override List<IXmlNode> ChildNodes
	{
		 get { } //Length: 364
	}

	private XDocument Document
	{
		 get { } //Length: 120
	}

	[Nullable(2)]
	public IXmlElement DocumentElement
	{
		[NullableContext(2)]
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

	[NullableContext(2)]
	public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	public override List<IXmlNode> get_ChildNodes() { }

	private XDocument get_Document() { }

	[NullableContext(2)]
	public IXmlElement get_DocumentElement() { }

	protected override bool get_HasChildNodes() { }

}

