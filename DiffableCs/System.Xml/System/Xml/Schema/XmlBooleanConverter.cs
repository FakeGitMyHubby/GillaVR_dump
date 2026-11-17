namespace System.Xml.Schema;

internal class XmlBooleanConverter : XmlBaseConverter
{

	protected XmlBooleanConverter(XmlSchemaType schemaType) { }

	public override object ChangeType(bool value, Type destinationType) { }

	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	public override bool ToBoolean(string value) { }

	public override bool ToBoolean(object value) { }

	public override string ToString(bool value) { }

	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

