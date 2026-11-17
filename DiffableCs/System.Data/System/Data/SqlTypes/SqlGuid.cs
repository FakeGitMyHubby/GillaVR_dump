namespace System.Data.SqlTypes;

[XmlSchemaProvider("GetXsdType")]
public struct SqlGuid : FixedList32Bytes<T>, T, FixedList32Bytes<T>
{
	private static readonly int s_sizeOfGuid; //Field offset: 0x0
	private static readonly int[] s_rgiGuidOrder; //Field offset: 0x8
	public static readonly SqlGuid Null; //Field offset: 0x10
	private byte[] m_value; //Field offset: 0x0

	public bool IsNull
	{
		 get { } //Length: 16
	}

	public Guid Value
	{
		 get { } //Length: 164
	}

	private static SqlGuid() { }

	private SqlGuid(bool fNull) { }

	public SqlGuid(Guid g) { }

	private static EComparison Compare(SqlGuid x, SqlGuid y) { }

	public int CompareTo(object value) { }

	public int CompareTo(SqlGuid value) { }

	public override bool Equals(object value) { }

	public bool get_IsNull() { }

	public Guid get_Value() { }

	public override int GetHashCode() { }

	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	public static SqlBoolean op_Equality(SqlGuid x, SqlGuid y) { }

	public static SqlBoolean op_GreaterThan(SqlGuid x, SqlGuid y) { }

	public static SqlGuid op_Implicit(Guid x) { }

	public static SqlBoolean op_LessThan(SqlGuid x, SqlGuid y) { }

	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	public override string ToString() { }

}

