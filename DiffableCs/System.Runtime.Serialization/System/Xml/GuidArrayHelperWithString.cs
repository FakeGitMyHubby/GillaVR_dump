namespace System.Xml;

internal class GuidArrayHelperWithString
{
	public static readonly GuidArrayHelperWithString Instance; //Field offset: 0x0

	private static GuidArrayHelperWithString() { }

	public GuidArrayHelperWithString() { }

	protected override int ReadArray(XmlDictionaryReader reader, string localName, string namespaceUri, Guid[] array, int offset, int count) { }

	protected override void WriteArray(XmlDictionaryWriter writer, string prefix, string localName, string namespaceUri, Guid[] array, int offset, int count) { }

}

