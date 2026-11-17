namespace System.Runtime.Serialization;

public static class XmlSerializableServices
{
	internal static readonly string ReadNodesMethodName; //Field offset: 0x0
	internal static string WriteNodesMethodName; //Field offset: 0x8
	internal static string AddDefaultSchemaMethodName; //Field offset: 0x10

	private static XmlSerializableServices() { }

	private static bool IsValidAttribute(XmlReader xmlReader) { }

	public static XmlNode[] ReadNodes(XmlReader xmlReader) { }

}

