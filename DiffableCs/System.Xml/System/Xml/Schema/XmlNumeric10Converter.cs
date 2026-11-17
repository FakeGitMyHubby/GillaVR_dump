namespace System.Xml.Schema;

internal class XmlNumeric10Converter : XmlBaseConverter
{

	protected XmlNumeric10Converter(XmlSchemaType schemaType) { }

	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(long value, Type destinationType) { }

	public override object ChangeType(int value, Type destinationType) { }

	public override object ChangeType(decimal value, Type destinationType) { }

	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	public override decimal ToDecimal(object value) { }

	public override decimal ToDecimal(string value) { }

	public override int ToInt32(object value) { }

	public override int ToInt32(string value) { }

	public override int ToInt32(long value) { }

	public override long ToInt64(string value) { }

	public override long ToInt64(object value) { }

	public override long ToInt64(int value) { }

	public override string ToString(int value) { }

	public override string ToString(long value) { }

	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	public override string ToString(decimal value) { }

}

