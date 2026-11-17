namespace System.Xml;

public abstract class XmlWriter : Action<CreateRemoteUserResponse>
{
	private char[] writeNodeBuffer; //Field offset: 0x10

	public abstract WriteState WriteState
	{
		 get { } //Length: 0
	}

	public virtual string XmlLang
	{
		 get { } //Length: 24
	}

	public virtual XmlSpace XmlSpace
	{
		 get { } //Length: 8
	}

	protected XmlWriter() { }

	public virtual void Close() { }

	public static XmlWriter Create(Stream output, XmlWriterSettings settings) { }

	public static XmlWriter Create(TextWriter output, XmlWriterSettings settings) { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	public abstract void Flush() { }

	public abstract WriteState get_WriteState() { }

	public virtual string get_XmlLang() { }

	public virtual XmlSpace get_XmlSpace() { }

	public abstract string LookupPrefix(string ns) { }

	public virtual void WriteAttributes(XmlReader reader, bool defattr) { }

	public void WriteAttributeString(string localName, string ns, string value) { }

	public void WriteAttributeString(string localName, string value) { }

	public void WriteAttributeString(string prefix, string localName, string ns, string value) { }

	public abstract void WriteBase64(byte[] buffer, int index, int count) { }

	public virtual void WriteBinHex(byte[] buffer, int index, int count) { }

	public abstract void WriteCData(string text) { }

	public abstract void WriteCharEntity(char ch) { }

	public abstract void WriteChars(char[] buffer, int index, int count) { }

	public abstract void WriteComment(string text) { }

	public abstract void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public void WriteElementString(string localName, string ns, string value) { }

	public void WriteElementString(string localName, string value) { }

	public abstract void WriteEndAttribute() { }

	public abstract void WriteEndDocument() { }

	public abstract void WriteEndElement() { }

	public abstract void WriteEntityRef(string name) { }

	public abstract void WriteFullEndElement() { }

	public virtual void WriteNode(XmlReader reader, bool defattr) { }

	public abstract void WriteProcessingInstruction(string name, string text) { }

	public virtual void WriteQualifiedName(string localName, string ns) { }

	public abstract void WriteRaw(char[] buffer, int index, int count) { }

	public abstract void WriteRaw(string data) { }

	public abstract void WriteStartAttribute(string prefix, string localName, string ns) { }

	public abstract void WriteStartDocument() { }

	public abstract void WriteStartDocument(bool standalone) { }

	public void WriteStartElement(string localName, string ns) { }

	public void WriteStartElement(string localName) { }

	public abstract void WriteStartElement(string prefix, string localName, string ns) { }

	public abstract void WriteString(string text) { }

	public abstract void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public virtual void WriteValue(decimal value) { }

	public virtual void WriteValue(double value) { }

	public virtual void WriteValue(long value) { }

	public virtual void WriteValue(DateTime value) { }

	public virtual void WriteValue(bool value) { }

	public virtual void WriteValue(string value) { }

	public virtual void WriteValue(object value) { }

	public virtual void WriteValue(float value) { }

	public virtual void WriteValue(int value) { }

	public abstract void WriteWhitespace(string ws) { }

}

