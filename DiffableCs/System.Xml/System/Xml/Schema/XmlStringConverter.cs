namespace System.Xml.Schema;

internal class XmlStringConverter : XmlBaseConverter
{

	protected XmlStringConverter(XmlSchemaType schemaType) { }

	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

