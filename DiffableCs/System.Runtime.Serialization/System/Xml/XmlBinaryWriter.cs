namespace System.Xml;

internal class XmlBinaryWriter : XmlBaseWriter
{
	private XmlBinaryNodeWriter writer; //Field offset: 0x98
	private char[] chars; //Field offset: 0xA0
	private byte[] bytes; //Field offset: 0xA8

	public XmlBinaryWriter() { }

	private void CheckArray(Array array, int offset, int count) { }

	public void SetOutput(Stream stream, IXmlDictionary dictionary, XmlBinaryWriterSession session, bool ownsStream) { }

	private void UnsafeWriteArray(string prefix, string localName, string namespaceUri, XmlBinaryNodeType nodeType, int count, byte* array, byte* arrayMax) { }

	private void UnsafeWriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, XmlBinaryNodeType nodeType, int count, byte* array, byte* arrayMax) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, long[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, TimeSpan[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, Guid[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, Guid[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, DateTime[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, DateTime[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, decimal[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, decimal[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, double[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, double[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, float[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, long[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, TimeSpan[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, int[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, int[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, short[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, short[] array, int offset, int count) { }

	public override void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, bool[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, bool[] array, int offset, int count) { }

	public override void WriteArray(string prefix, string localName, string namespaceUri, float[] array, int offset, int count) { }

	private void WriteEndArray() { }

	private void WriteStartArray(string prefix, string localName, string namespaceUri, int count) { }

	private void WriteStartArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, int count) { }

	protected override void WriteTextNode(XmlDictionaryReader reader, bool attribute) { }

}

