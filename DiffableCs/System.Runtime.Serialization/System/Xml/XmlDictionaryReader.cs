namespace System.Xml;

public abstract class XmlDictionaryReader : XmlReader
{
	private struct XmlnsAttribute
	{
		public int prefixOffset; //Field offset: 0x0
		public int prefixLength; //Field offset: 0x4
		public int nsOffset; //Field offset: 0x8
		public int nsLength; //Field offset: 0xC
		public bool referred; //Field offset: 0x10

	}


	public virtual XmlDictionaryReaderQuotas Quotas
	{
		 get { } //Length: 136
	}

	protected XmlDictionaryReader() { }

	private void CheckArray(Array array, int offset, int count) { }

	public static XmlDictionaryReader CreateBinaryReader(Stream stream, XmlDictionaryReaderQuotas quotas) { }

	public static XmlDictionaryReader CreateBinaryReader(Stream stream, IXmlDictionary dictionary, XmlDictionaryReaderQuotas quotas) { }

	public static XmlDictionaryReader CreateBinaryReader(Stream stream, IXmlDictionary dictionary, XmlDictionaryReaderQuotas quotas, XmlBinaryReaderSession session) { }

	public static XmlDictionaryReader CreateBinaryReader(Stream stream, IXmlDictionary dictionary, XmlDictionaryReaderQuotas quotas, XmlBinaryReaderSession session, OnXmlDictionaryReaderClose onClose) { }

	public static XmlDictionaryReader CreateDictionaryReader(XmlReader reader) { }

	public virtual XmlDictionaryReaderQuotas get_Quotas() { }

	public virtual int IndexOfLocalName(XmlDictionaryString[] localNames, XmlDictionaryString namespaceUri) { }

	public virtual bool IsLocalName(string localName) { }

	public virtual bool IsLocalName(XmlDictionaryString localName) { }

	public virtual bool IsNamespaceUri(string namespaceUri) { }

	public virtual bool IsNamespaceUri(XmlDictionaryString namespaceUri) { }

	public virtual bool IsStartArray(out Type type) { }

	public virtual bool IsStartElement(XmlDictionaryString localName, XmlDictionaryString namespaceUri) { }

	protected bool IsTextNode(XmlNodeType nodeType) { }

	public virtual void MoveToStartElement() { }

	public virtual int ReadArray(string localName, string namespaceUri, decimal[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, double[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, double[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, float[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, int[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, long[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, long[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, TimeSpan[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, int[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, bool[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, bool[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, float[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, decimal[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, short[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, TimeSpan[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, short[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, Guid[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, DateTime[] array, int offset, int count) { }

	public virtual int ReadArray(string localName, string namespaceUri, DateTime[] array, int offset, int count) { }

	public virtual int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, Guid[] array, int offset, int count) { }

	public override object ReadContentAs(Type type, IXmlNamespaceResolver namespaceResolver) { }

	public virtual byte[] ReadContentAsBase64() { }

	internal byte[] ReadContentAsBase64(int maxByteArrayContentLength, int maxInitialCount) { }

	private byte[] ReadContentAsBytes(bool base64, int maxByteArrayContentLength) { }

	public virtual int ReadContentAsChars(char[] chars, int offset, int count) { }

	public override decimal ReadContentAsDecimal() { }

	public override float ReadContentAsFloat() { }

	public virtual Guid ReadContentAsGuid() { }

	protected string ReadContentAsString(int maxStringContentLength) { }

	public override string ReadContentAsString() { }

	public virtual TimeSpan ReadContentAsTimeSpan() { }

	public virtual UniqueId ReadContentAsUniqueId() { }

	public virtual byte[] ReadElementContentAsBase64() { }

	public override bool ReadElementContentAsBoolean() { }

	public override DateTime ReadElementContentAsDateTime() { }

	public override decimal ReadElementContentAsDecimal() { }

	public override double ReadElementContentAsDouble() { }

	public override float ReadElementContentAsFloat() { }

	public virtual Guid ReadElementContentAsGuid() { }

	public override int ReadElementContentAsInt() { }

	public override long ReadElementContentAsLong() { }

	public override string ReadElementContentAsString() { }

	public virtual TimeSpan ReadElementContentAsTimeSpan() { }

	protected string ReadString(int maxStringContentLength) { }

	public override string ReadString() { }

	public virtual int ReadValueAsBase64(byte[] buffer, int offset, int count) { }

	public virtual bool TryGetArrayLength(out int count) { }

	public virtual bool TryGetBase64ContentLength(out int length) { }

	public virtual bool TryGetLocalNameAsDictionaryString(out XmlDictionaryString localName) { }

	public virtual bool TryGetNamespaceUriAsDictionaryString(out XmlDictionaryString namespaceUri) { }

	public virtual bool TryGetValueAsDictionaryString(out XmlDictionaryString value) { }

}

