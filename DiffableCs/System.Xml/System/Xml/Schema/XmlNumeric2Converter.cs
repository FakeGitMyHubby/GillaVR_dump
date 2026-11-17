namespace System.Xml.Schema;

internal class XmlNumeric2Converter : XmlBaseConverter
{

	protected XmlNumeric2Converter(XmlSchemaType schemaType) { }

	public override object ChangeType(double value, Type destinationType) { }

	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	public override double ToDouble(string value) { }

	public override double ToDouble(object value) { }

	public override float ToSingle(double value) { }

	public override float ToSingle(string value) { }

	public override float ToSingle(object value) { }

	public override string ToString(double value) { }

	public override string ToString(float value) { }

	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

