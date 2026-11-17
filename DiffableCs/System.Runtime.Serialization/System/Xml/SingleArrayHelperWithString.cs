namespace System.Xml;

internal class SingleArrayHelperWithString
{
	public static readonly SingleArrayHelperWithString Instance; //Field offset: 0x0

	private static SingleArrayHelperWithString() { }

	public SingleArrayHelperWithString() { }

	protected override int ReadArray(XmlDictionaryReader reader, string localName, string namespaceUri, float[] array, int offset, int count) { }

	protected override void WriteArray(XmlDictionaryWriter writer, string prefix, string localName, string namespaceUri, float[] array, int offset, int count) { }

}

