namespace Newtonsoft.Json.Converters;

public class XmlNodeConverter : JsonConverter
{
	internal static readonly List<IXmlNode> EmptyChildNodes; //Field offset: 0x0
	private const string TextName = null; //Field offset: 0x0
	private const string CommentName = null; //Field offset: 0x0
	private const string CDataName = null; //Field offset: 0x0
	private const string WhitespaceName = null; //Field offset: 0x0
	private const string SignificantWhitespaceName = null; //Field offset: 0x0
	private const string DeclarationName = null; //Field offset: 0x0
	private const string JsonNamespaceUri = null; //Field offset: 0x0
	private string <DeserializeRootElementName>k__BackingField; //Field offset: 0x10
	private bool <WriteArrayAttribute>k__BackingField; //Field offset: 0x18
	private bool <OmitRootObject>k__BackingField; //Field offset: 0x19
	private bool <EncodeSpecialCharacters>k__BackingField; //Field offset: 0x1A

	public string DeserializeRootElementName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool EncodeSpecialCharacters
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool OmitRootObject
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool WriteArrayAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static XmlNodeConverter() { }

	public XmlNodeConverter() { }

	private static void AddAttribute(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName, string attributeName, XmlNamespaceManager manager, string attributePrefix) { }

	private void AddJsonArrayAttribute(IXmlElement element, IXmlDocument document) { }

	private static bool AllSameName(IXmlNode node) { }

	public override bool CanConvert(Type valueType) { }

	private static string ConvertTokenToXmlValue(JsonReader reader) { }

	private void CreateDocumentType(JsonReader reader, IXmlDocument document, IXmlNode currentNode) { }

	private IXmlElement CreateElement(string elementName, IXmlDocument document, string elementPrefix, XmlNamespaceManager manager) { }

	private void CreateElement(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string elementName, XmlNamespaceManager manager, string elementPrefix, Dictionary<string, string> attributeNameValues) { }

	private void CreateInstruction(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName) { }

	private void DeserializeNode(JsonReader reader, IXmlDocument document, XmlNamespaceManager manager, IXmlNode currentNode) { }

	private void DeserializeValue(JsonReader reader, IXmlDocument document, XmlNamespaceManager manager, string propertyName, IXmlNode currentNode) { }

	public string get_DeserializeRootElementName() { }

	public bool get_EncodeSpecialCharacters() { }

	public bool get_OmitRootObject() { }

	public bool get_WriteArrayAttribute() { }

	private string GetPropertyName(IXmlNode node, XmlNamespaceManager manager) { }

	private bool IsArray(IXmlNode node) { }

	private bool IsNamespaceAttribute(string attributeName, out string prefix) { }

	private bool IsXmlNode(Type valueType) { }

	private bool IsXObject(Type valueType) { }

	private void PushParentNamespaces(IXmlNode node, XmlNamespaceManager manager) { }

	private void ReadArrayElements(JsonReader reader, IXmlDocument document, string propertyName, IXmlNode currentNode, XmlNamespaceManager manager) { }

	private Dictionary<string, string> ReadAttributeElements(JsonReader reader, XmlNamespaceManager manager) { }

	private void ReadElement(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName, XmlNamespaceManager manager) { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	private string ResolveFullName(IXmlNode node, XmlNamespaceManager manager) { }

	private void SerializeGroupedNodes(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName) { }

	private void SerializeNode(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName) { }

	public void set_DeserializeRootElementName(string value) { }

	public void set_EncodeSpecialCharacters(bool value) { }

	public void set_OmitRootObject(bool value) { }

	public void set_WriteArrayAttribute(bool value) { }

	private bool ShouldReadInto(JsonReader reader) { }

	private bool ValueAttributes(List<IXmlNode> c) { }

	private IXmlNode WrapXml(object value) { }

	private void WriteGroupedNodes(JsonWriter writer, XmlNamespaceManager manager, bool writePropertyName, IXmlNode node, string elementNames) { }

	private void WriteGroupedNodes(JsonWriter writer, XmlNamespaceManager manager, bool writePropertyName, List<IXmlNode> groupedNodes, string elementNames) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

