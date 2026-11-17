namespace System.Runtime.Serialization;

internal class SchemaExporter
{
	private static XmlQualifiedName actualTypeAnnotationName; //Field offset: 0x0

	internal static XmlQualifiedName ActualTypeAnnotationName
	{
		 get { } //Length: 244
	}

	private static XmlSchemaComplexType CreateAnyElementType() { }

	private static XmlSchemaComplexType CreateAnyType() { }

	private static XmlElement ExportActualType(XmlQualifiedName typeName, XmlDocument xmlDoc) { }

	internal static XmlQualifiedName get_ActualTypeAnnotationName() { }

	private static XmlSchemaAnnotation GetSchemaAnnotation(XmlNode[] nodes) { }

	internal static void GetXmlTypeInfo(Type type, out XmlQualifiedName stableName, out XmlSchemaType xsdType, out bool hasRoot) { }

	private static bool InvokeSchemaProviderMethod(Type clrType, XmlSchemaSet schemas, out XmlQualifiedName stableName, out XmlSchemaType xsdType, out bool hasRoot) { }

	internal static bool IsSpecialXmlType(Type type, out XmlQualifiedName typeName, out XmlSchemaType xsdType, out bool hasRoot) { }

}

