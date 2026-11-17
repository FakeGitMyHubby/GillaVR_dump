namespace System.Data.SqlTypes;

[DefaultMember("Item")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlBinary : FixedBuffer4<FilterParameter>, T, FixedBuffer4<FilterParameter>
{
	public static readonly SqlBinary Null; //Field offset: 0x0
	private byte[] _value; //Field offset: 0x0

	public bool IsNull
	{
		 get { } //Length: 16
	}

	public byte[] Value
	{
		 get { } //Length: 212
	}

	private static SqlBinary() { }

	private SqlBinary(bool fNull) { }

	public SqlBinary(byte[] value) { }

	public int CompareTo(object value) { }

	public int CompareTo(SqlBinary value) { }

	public override bool Equals(object value) { }

	public bool get_IsNull() { }

	public byte[] get_Value() { }

	public override int GetHashCode() { }

	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	internal static int HashByteArray(byte[] rgbValue, int length) { }

	public static SqlBoolean op_Equality(SqlBinary x, SqlBinary y) { }

	public static SqlBoolean op_GreaterThan(SqlBinary x, SqlBinary y) { }

	public static SqlBinary op_Implicit(byte[] x) { }

	public static SqlBoolean op_LessThan(SqlBinary x, SqlBinary y) { }

	private static EComparison PerformCompareByte(byte[] x, byte[] y) { }

	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	public override string ToString() { }

}

