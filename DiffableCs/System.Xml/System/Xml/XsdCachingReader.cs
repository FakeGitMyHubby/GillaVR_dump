namespace System.Xml;

[DefaultMember("Item")]
internal class XsdCachingReader : XmlReader, T
{
	private class AttributeValueCache
	{
		private class Item
		{
			internal ItemType type; //Field offset: 0x10
			internal object data; //Field offset: 0x18

			internal Item() { }

			internal void Set(ItemType type, object data) { }

		}

		private enum ItemType : int
		{
			EntityRef = null,
			CharEntity = null,
			SurrogateCharEntity = null,
			Whitespace = null,
			String = null,
			StringChars = null,
			Raw = null,
			RawChars = null,
			ValueString = null,
		}

		internal class ValidationEventHandling : Action<CreateOrUpdateToxModResponse>
		{
			private XmlValidatingReaderImpl reader; //Field offset: 0x10
			private ValidationEventHandler eventHandler; //Field offset: 0x18

			private object System.Xml.IValidationEventHandling.EventHandler
			{
				 get { } //Length: 8
			}

			internal ValidationEventHandling(XmlValidatingReaderImpl reader) { }

			internal void AddHandler(ValidationEventHandler handler) { }

			private object System.Xml.IValidationEventHandling.get_EventHandler() { }

			private void System.Xml.IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity) { }

		}

		private StringBuilder stringValue; //Field offset: 0x10
		private string singleStringValue; //Field offset: 0x18
		private Item[] items; //Field offset: 0x20
		private int firstItem; //Field offset: 0x28
		private int lastItem; //Field offset: 0x2C

		internal string StringValue
		{
			 get { } //Length: 44
		}

		public AttributeValueCache() { }

		private void AddItem(ItemType type, object data) { }

		internal void Clear() { }

		internal string get_StringValue() { }

		internal void Replay(XmlWriter writer) { }

		private void StartComplexValue() { }

		internal void Trim() { }

		internal void WriteCharEntity(char ch) { }

		internal void WriteChars(char[] buffer, int index, int count) { }

		internal void WriteEntityRef(string name) { }

		internal void WriteRaw(char[] buffer, int index, int count) { }

		internal void WriteRaw(string data) { }

		internal void WriteString(string text) { }

		internal void WriteSurrogateCharEntity(char lowChar, char highChar) { }

		internal void WriteValue(string value) { }

		internal void WriteWhitespace(string ws) { }

	}

	private XmlReader coreReader; //Field offset: 0x10
	private XmlNameTable coreReaderNameTable; //Field offset: 0x18
	private ValidatingReaderNodeData[] contentEvents; //Field offset: 0x20
	private ValidatingReaderNodeData[] attributeEvents; //Field offset: 0x28
	private ValidatingReaderNodeData cachedNode; //Field offset: 0x30
	private CachingReaderState cacheState; //Field offset: 0x38
	private int contentIndex; //Field offset: 0x3C
	private int attributeCount; //Field offset: 0x40
	private bool returnOriginalStringValues; //Field offset: 0x44
	private CachingEventHandler cacheHandler; //Field offset: 0x48
	private int currentAttrIndex; //Field offset: 0x50
	private int currentContentIndex; //Field offset: 0x54
	private bool readAhead; //Field offset: 0x58
	private IXmlLineInfo lineInfo; //Field offset: 0x60
	private ValidatingReaderNodeData textNode; //Field offset: 0x68

	public override int AttributeCount
	{
		 get { } //Length: 8
	}

	public override string BaseURI
	{
		 get { } //Length: 32
	}

	public override int Depth
	{
		 get { } //Length: 24
	}

	public override bool EOF
	{
		 get { } //Length: 52
	}

	public override bool IsDefault
	{
		 get { } //Length: 8
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 8
	}

	public override string LocalName
	{
		 get { } //Length: 24
	}

	public override string Name
	{
		 get { } //Length: 32
	}

	public override string NamespaceURI
	{
		 get { } //Length: 24
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 8
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 24
	}

	public override string Prefix
	{
		 get { } //Length: 24
	}

	public override char QuoteChar
	{
		 get { } //Length: 32
	}

	public override ReadState ReadState
	{
		 get { } //Length: 32
	}

	public override XmlReaderSettings Settings
	{
		 get { } //Length: 28
	}

	private int System.Xml.IXmlLineInfo.LineNumber
	{
		 get { } //Length: 24
	}

	private int System.Xml.IXmlLineInfo.LinePosition
	{
		 get { } //Length: 24
	}

	public override string Value
	{
		 get { } //Length: 52
	}

	public override string XmlLang
	{
		 get { } //Length: 32
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 32
	}

	internal XsdCachingReader(XmlReader reader, IXmlLineInfo lineInfo, CachingEventHandler handlerMethod) { }

	private ValidatingReaderNodeData AddAttribute(int attIndex) { }

	private ValidatingReaderNodeData AddContent(XmlNodeType nodeType) { }

	private void ClearAttributesInfo() { }

	public override void Close() { }

	private ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth) { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override int get_Depth() { }

	public override bool get_EOF() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	public override XmlReaderSettings get_Settings() { }

	public override string get_Value() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(int i) { }

	public override string GetAttribute(string name, string namespaceURI) { }

	public override string GetAttribute(string name) { }

	private int GetAttributeIndexWithoutPrefix(string name) { }

	private int GetAttributeIndexWithPrefix(string name) { }

	internal XmlReader GetCoreReader() { }

	internal IXmlLineInfo GetLineInfo() { }

	private void Init() { }

	public override string LookupNamespace(string prefix) { }

	public override void MoveToAttribute(int i) { }

	public override bool MoveToAttribute(string name, string ns) { }

	public override bool MoveToAttribute(string name) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	internal string ReadOriginalContentAsString() { }

	private void RecordAttributes() { }

	internal void RecordEndElementNode() { }

	internal ValidatingReaderNodeData RecordTextNode(string textValue, string originalStringValue, int depth, int lineNo, int linePos) { }

	internal void Reset(XmlReader reader) { }

	public override void ResolveEntity() { }

	internal void SetToReplayMode() { }

	public override void Skip() { }

	internal void SwitchTextNodeAndEndElement(string textValue, string originalStringValue) { }

	private int System.Xml.IXmlLineInfo.get_LineNumber() { }

	private int System.Xml.IXmlLineInfo.get_LinePosition() { }

	private bool System.Xml.IXmlLineInfo.HasLineInfo() { }

}

