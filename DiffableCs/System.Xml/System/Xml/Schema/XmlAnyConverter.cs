namespace System.Xml.Schema;

internal class XmlAnyConverter : XmlBaseConverter
{
	public static readonly XmlValueConverter Item; //Field offset: 0x0
	public static readonly XmlValueConverter AnyAtomic; //Field offset: 0x8

	private static XmlAnyConverter() { }

	protected XmlAnyConverter(XmlTypeCode typeCode) { }

	public override object ChangeType(decimal value, Type destinationType) { }

	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(long value, Type destinationType) { }

	public override object ChangeType(int value, Type destinationType) { }

	public override object ChangeType(double value, Type destinationType) { }

	public override object ChangeType(bool value, Type destinationType) { }

	public override object ChangeType(DateTime value, Type destinationType) { }

	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override bool ToBoolean(object value) { }

	public override DateTime ToDateTime(object value) { }

	public override DateTimeOffset ToDateTimeOffset(object value) { }

	public override decimal ToDecimal(object value) { }

	public override double ToDouble(object value) { }

	public override int ToInt32(object value) { }

	public override long ToInt64(object value) { }

	private XPathNavigator ToNavigator(XPathNavigator nav) { }

	public override float ToSingle(object value) { }

}

