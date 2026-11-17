namespace System.Xml.Schema;

public sealed class XmlAtomicValue : XPathItem, Action<DeleteNintendoResponse>
{
	private struct Union
	{
		public bool boolVal; //Field offset: 0x0
		public double dblVal; //Field offset: 0x0
		public long i64Val; //Field offset: 0x0
		public int i32Val; //Field offset: 0x0
		public DateTime dtVal; //Field offset: 0x0

	}

	private sealed class XdrEntry
	{
		internal Token _Name; //Field offset: 0x10
		internal int[] _NextStates; //Field offset: 0x18
		internal XdrAttributeEntry[] _Attributes; //Field offset: 0x20
		internal XdrInitFunction _InitFunc; //Field offset: 0x28
		internal XdrBeginChildFunction _BeginChildFunc; //Field offset: 0x30
		internal XdrEndChildFunction _EndChildFunc; //Field offset: 0x38
		internal bool _AllowText; //Field offset: 0x40

		internal XdrEntry(Token n, int[] states, XdrAttributeEntry[] attributes, XdrInitFunction init, XdrBeginChildFunction begin, XdrEndChildFunction end, bool fText) { }

	}

	private XmlSchemaType xmlType; //Field offset: 0x10
	private object objVal; //Field offset: 0x18
	private TypeCode clrType; //Field offset: 0x20
	private Union unionVal; //Field offset: 0x28
	private NamespacePrefixForQName nsPrefix; //Field offset: 0x30

	public override object TypedValue
	{
		 get { } //Length: 456
	}

	public override string Value
	{
		 get { } //Length: 248
	}

	public override bool ValueAsBoolean
	{
		 get { } //Length: 208
	}

	public override DateTime ValueAsDateTime
	{
		 get { } //Length: 228
	}

	public override double ValueAsDouble
	{
		 get { } //Length: 224
	}

	public override int ValueAsInt
	{
		 get { } //Length: 216
	}

	public override long ValueAsLong
	{
		 get { } //Length: 228
	}

	public override Type ValueType
	{
		 get { } //Length: 40
	}

	public override XmlSchemaType XmlType
	{
		 get { } //Length: 8
	}

	internal XmlAtomicValue(XmlSchemaType xmlType, bool value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, object value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, string value, IXmlNamespaceResolver nsResolver) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, string value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, object value, IXmlNamespaceResolver nsResolver) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, int value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, double value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, DateTime value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, long value) { }

	public override object get_TypedValue() { }

	public override string get_Value() { }

	public override bool get_ValueAsBoolean() { }

	public override DateTime get_ValueAsDateTime() { }

	public override double get_ValueAsDouble() { }

	public override int get_ValueAsInt() { }

	public override long get_ValueAsLong() { }

	public override Type get_ValueType() { }

	public override XmlSchemaType get_XmlType() { }

	private string GetPrefixFromQName(string value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	public override object ValueAs(Type type, IXmlNamespaceResolver nsResolver) { }

}

