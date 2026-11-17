namespace System.Xml;

internal class XmlAsyncCheckReaderWithNS : XmlAsyncCheckReader, Action<ConsumeXboxEntitlementsResult>
{
	private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver; //Field offset: 0x20

	public XmlAsyncCheckReaderWithNS(XmlReader reader) { }

	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

}

