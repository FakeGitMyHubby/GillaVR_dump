namespace System.Xml;

internal class DecimalArrayHelperWithString
{
	public static readonly DecimalArrayHelperWithString Instance; //Field offset: 0x0

	private static DecimalArrayHelperWithString() { }

	public DecimalArrayHelperWithString() { }

	protected override int ReadArray(XmlDictionaryReader reader, string localName, string namespaceUri, decimal[] array, int offset, int count) { }

	protected override void WriteArray(XmlDictionaryWriter writer, string prefix, string localName, string namespaceUri, decimal[] array, int offset, int count) { }

}

