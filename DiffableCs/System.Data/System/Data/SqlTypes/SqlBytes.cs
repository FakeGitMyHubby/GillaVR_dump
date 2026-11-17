namespace System.Data.SqlTypes;

[DefaultMember("Item")]
[XmlSchemaProvider("GetXsdType")]
public sealed class SqlBytes : T, FixedList32Bytes<T>, T
{
	internal byte[] _rgbBuf; //Field offset: 0x10
	private long _lCurLen; //Field offset: 0x18
	internal Stream _stream; //Field offset: 0x20
	private SqlBytesCharsState _state; //Field offset: 0x28
	private byte[] _rgbWorkBuf; //Field offset: 0x30

	public byte[] Buffer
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

	public static SqlBytes Null
	{
		 get { } //Length: 84
	}

	public byte[] Value
	{
		 get { } //Length: 460
	}

	public SqlBytes() { }

	public SqlBytes(byte[] buffer) { }

	public SqlBytes(SqlBinary value) { }

	private void CopyStreamToBuffer() { }

	internal bool FStream() { }

	public byte[] get_Buffer() { }

	public bool get_IsNull() { }

	public long get_Length() { }

	public static SqlBytes get_Null() { }

	public byte[] get_Value() { }

	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	private void SetBuffer(byte[] buffer) { }

	public void SetNull() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader r) { }

	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

}

