namespace System.Xml.Schema;

internal class XmlDateTimeConverter : XmlBaseConverter
{

	protected XmlDateTimeConverter(XmlSchemaType schemaType) { }

	public override object ChangeType(DateTime value, Type destinationType) { }

	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	public override DateTime ToDateTime(DateTimeOffset value) { }

	public override DateTime ToDateTime(string value) { }

	public override DateTime ToDateTime(object value) { }

	public override DateTimeOffset ToDateTimeOffset(DateTime value) { }

	public override DateTimeOffset ToDateTimeOffset(string value) { }

	public override DateTimeOffset ToDateTimeOffset(object value) { }

	public override string ToString(DateTime value) { }

	public override string ToString(DateTimeOffset value) { }

	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

