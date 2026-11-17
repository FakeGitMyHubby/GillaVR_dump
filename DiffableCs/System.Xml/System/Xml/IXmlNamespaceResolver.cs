namespace System.Xml;

public interface IXmlNamespaceResolver
{

	public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	public string LookupNamespace(string prefix) { }

	public string LookupPrefix(string namespaceName) { }

}

