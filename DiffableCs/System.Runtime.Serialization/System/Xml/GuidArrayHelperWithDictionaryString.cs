namespace System.Xml;

internal class GuidArrayHelperWithDictionaryString
{
	public static readonly GuidArrayHelperWithDictionaryString Instance; //Field offset: 0x0

	private static GuidArrayHelperWithDictionaryString() { }

	public GuidArrayHelperWithDictionaryString() { }

	protected override int ReadArray(XmlDictionaryReader reader, XmlDictionaryString localName, XmlDictionaryString namespaceUri, Guid[] array, int offset, int count) { }

	protected override void WriteArray(XmlDictionaryWriter writer, string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, Guid[] array, int offset, int count) { }

}

