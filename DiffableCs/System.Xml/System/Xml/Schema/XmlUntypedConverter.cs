namespace System.Xml.Schema;

internal class XmlUntypedConverter : XmlListConverter
{
	public static readonly XmlValueConverter Untyped; //Field offset: 0x0
	public static readonly XmlValueConverter UntypedList; //Field offset: 0x8
	private bool allowListToList; //Field offset: 0x30

	private static XmlUntypedConverter() { }

	protected XmlUntypedConverter() { }

	protected XmlUntypedConverter(XmlUntypedConverter atomicConverter, bool allowListToList) { }

	protected override object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(double value, Type destinationType) { }

	public override object ChangeType(DateTime value, Type destinationType) { }

	public override object ChangeType(bool value, Type destinationType) { }

	public override object ChangeType(int value, Type destinationType) { }

	public override object ChangeType(long value, Type destinationType) { }

	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(decimal value, Type destinationType) { }

	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	private bool SupportsType(Type clrType) { }

	public override bool ToBoolean(string value) { }

	public override bool ToBoolean(object value) { }

	public override DateTime ToDateTime(object value) { }

	public override DateTime ToDateTime(string value) { }

	public override DateTimeOffset ToDateTimeOffset(object value) { }

	public override DateTimeOffset ToDateTimeOffset(string value) { }

	public override decimal ToDecimal(object value) { }

	public override decimal ToDecimal(string value) { }

	public override double ToDouble(object value) { }

	public override double ToDouble(string value) { }

	public override int ToInt32(object value) { }

	public override int ToInt32(string value) { }

	public override long ToInt64(string value) { }

	public override long ToInt64(object value) { }

	public override float ToSingle(object value) { }

	public override float ToSingle(string value) { }

	public override string ToString(DateTimeOffset value) { }

	public override string ToString(float value) { }

	public override string ToString(long value) { }

	public override string ToString(int value) { }

	public override string ToString(double value) { }

	public override string ToString(decimal value) { }

	public override string ToString(bool value) { }

	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	public override string ToString(DateTime value) { }

}

