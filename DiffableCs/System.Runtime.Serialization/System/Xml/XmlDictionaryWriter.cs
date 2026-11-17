namespace System.Xml;

public abstract class XmlDictionaryWriter : XmlWriter
{
	private class EmptyStringDictionary : Func<TextShadow, TextShadow, bool>
	{
		private XmlDictionaryString empty; //Field offset: 0x10

		public XmlDictionaryString EmptyString
		{
			 get { } //Length: 8
		}

		public EmptyStringDictionary() { }

		public XmlDictionaryString get_EmptyString() { }

		public bool TryLookup(int key, out XmlDictionaryString result) { }

		public bool TryLookup(XmlDictionaryString value, out XmlDictionaryString result) { }

	}


	protected XmlDictionaryWriter() { }

	private void CheckArray(Array array, int offset, int count) { }

	public static XmlDictionaryWriter CreateBinaryWriter(Stream stream, IXmlDictionary dictionary, XmlBinaryWriterSession session, bool ownsStream) { }

	public static XmlDictionaryWriter CreateBinaryWriter(Stream stream) { }

	public static XmlDictionaryWriter CreateBinaryWriter(Stream stream, IXmlDictionary dictionary, XmlBinaryWriterSession session) { }

	public static XmlDictionaryWriter CreateBinaryWriter(Stream stream, IXmlDictionary dictionary) { }

	public static XmlDictionaryWriter CreateDictionaryWriter(XmlWriter writer) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, Guid[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, bool[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, short[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, short[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, int[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, int[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, long[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, long[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, float[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, TimeSpan[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, double[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, double[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, decimal[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, decimal[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, DateTime[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, DateTime[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, Guid[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, float[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, string localName, string namespaceUri, bool[] array, int offset, int count) { }

	public virtual void WriteArray(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, TimeSpan[] array, int offset, int count) { }

	private void WriteArrayNode(XmlDictionaryReader reader, Type type) { }

	private void WriteArrayNode(XmlDictionaryReader reader, string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri, Type type) { }

	private void WriteArrayNode(XmlDictionaryReader reader, string prefix, string localName, string namespaceUri, Type type) { }

	private void WriteElementNode(XmlDictionaryReader reader, bool defattr) { }

	public override void WriteNode(XmlReader reader, bool defattr) { }

	public virtual void WriteNode(XmlDictionaryReader reader, bool defattr) { }

	public virtual void WriteQualifiedName(XmlDictionaryString localName, XmlDictionaryString namespaceUri) { }

	public virtual void WriteStartAttribute(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri) { }

	public virtual void WriteStartElement(string prefix, XmlDictionaryString localName, XmlDictionaryString namespaceUri) { }

	public virtual void WriteString(XmlDictionaryString value) { }

	protected virtual void WriteTextNode(XmlDictionaryReader reader, bool isAttribute) { }

	public virtual void WriteValue(Guid value) { }

	public virtual void WriteValue(UniqueId value) { }

	public virtual void WriteValue(XmlDictionaryString value) { }

	public virtual void WriteValue(TimeSpan value) { }

	public virtual void WriteValue(IStreamProvider value) { }

	public virtual void WriteXmlnsAttribute(string prefix, XmlDictionaryString namespaceUri) { }

	public virtual void WriteXmlnsAttribute(string prefix, string namespaceUri) { }

}

