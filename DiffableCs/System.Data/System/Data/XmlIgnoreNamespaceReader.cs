namespace System.Data;

internal sealed class XmlIgnoreNamespaceReader : XmlNodeReader
{
	private List<string> _namespacesToIgnore; //Field offset: 0x30

	internal XmlIgnoreNamespaceReader(XmlDocument xdoc, string[] namespacesToIgnore) { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

}

