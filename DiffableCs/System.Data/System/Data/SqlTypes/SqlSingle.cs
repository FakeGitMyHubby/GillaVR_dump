namespace System.Data.SqlTypes;

public struct SqlSingle : LinkedList<ValueTuple<ConnectionGroup, WebOperation>>, T, LinkedList<ValueTuple<ConnectionGroup, WebConnection, Task>>
{
	public static readonly SqlSingle Null; //Field offset: 0x0
	public static readonly SqlSingle Zero; //Field offset: 0x8
	public static readonly SqlSingle MinValue; //Field offset: 0x10
	public static readonly SqlSingle MaxValue; //Field offset: 0x18
	private bool _fNotNull; //Field offset: 0x0
	private float _value; //Field offset: 0x4

	public bool IsNull
	{
		 get { } //Length: 16
	}

	public float Value
	{
		 get { } //Length: 68
	}

	private static SqlSingle() { }

	public SqlSingle(double value) { }

	private SqlSingle(bool fNull) { }

	public SqlSingle(float value) { }

	public int CompareTo(SqlSingle value) { }

	public int CompareTo(object value) { }

	public override bool Equals(object value) { }

	public bool get_IsNull() { }

	public float get_Value() { }

	public override int GetHashCode() { }

	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	public static SqlBoolean GreaterThan(SqlSingle x, SqlSingle y) { }

	public static SqlBoolean LessThan(SqlSingle x, SqlSingle y) { }

	public static SqlSingle op_Addition(SqlSingle x, SqlSingle y) { }

	public static SqlSingle op_Division(SqlSingle x, SqlSingle y) { }

	public static SqlBoolean op_Equality(SqlSingle x, SqlSingle y) { }

	public static SqlSingle op_Explicit(SqlDouble x) { }

	public static SqlBoolean op_GreaterThan(SqlSingle x, SqlSingle y) { }

	public static SqlSingle op_Implicit(SqlDecimal x) { }

	public static SqlSingle op_Implicit(float x) { }

	public static SqlSingle op_Implicit(SqlInt64 x) { }

	public static SqlSingle op_Implicit(SqlByte x) { }

	public static SqlSingle op_Implicit(SqlMoney x) { }

	public static SqlSingle op_Implicit(SqlInt16 x) { }

	public static SqlSingle op_Implicit(SqlInt32 x) { }

	public static SqlBoolean op_LessThan(SqlSingle x, SqlSingle y) { }

	public static SqlSingle op_Multiply(SqlSingle x, SqlSingle y) { }

	public static SqlSingle op_Subtraction(SqlSingle x, SqlSingle y) { }

	public static SqlSingle op_UnaryNegation(SqlSingle x) { }

	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	public SqlDouble ToSqlDouble() { }

	public override string ToString() { }

}

