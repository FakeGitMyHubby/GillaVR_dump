namespace System.Data.SqlTypes;

[DefaultMember("Item")]
[XmlSchemaProvider("GetXsdType")]
public sealed class SqlChars : FixedList32Bytes<T>, T, FixedList32Bytes<T>
{
	internal char[] _rgchBuf; //Field offset: 0x10
	private long _lCurLen; //Field offset: 0x18
	internal SqlStreamChars _stream; //Field offset: 0x20
	private SqlBytesCharsState _state; //Field offset: 0x28
	private char[] _rgchWorkBuf; //Field offset: 0x30

	public char[] Buffer
	{
		 get { } //Length: 40
	}

	public bool IsNull
	{
		 get { } //Length: 16
	}

	public long Length
	{
		 get { } //Length: 108
	}

	public static SqlChars Null
	{
		 get { } //Length: 84
	}

	public char[] Value
	{
		 get { } //Length: 452
	}

	public SqlChars() { }

	public SqlChars(char[] buffer) { }

	public SqlChars(SqlString value) { }

	private void CopyStreamToBuffer() { }

	internal bool FStream() { }

	public char[] get_Buffer() { }

	public bool get_IsNull() { }

	public long get_Length() { }

	public static SqlChars get_Null() { }

	public char[] get_Value() { }

	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	private void SetBuffer(char[] buffer) { }

	public void SetNull() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader r) { }

	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

}

