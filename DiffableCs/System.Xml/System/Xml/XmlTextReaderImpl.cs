namespace System.Xml;

internal class XmlTextReaderImpl : XmlReader, Action<CreateOrUpdateSteamResponse>, T
{
	private class DtdDefaultAttributeInfoToNodeDataComparer : T
	{
		private static IComparer<object> s_instance; //Field offset: 0x0

		internal static IComparer<object> Instance
		{
			 get { } //Length: 88
		}

		private static DtdDefaultAttributeInfoToNodeDataComparer() { }

		public DtdDefaultAttributeInfoToNodeDataComparer() { }

		public int Compare(object x, object y) { }

		internal static IComparer<object> get_Instance() { }

	}

	internal class DtdParserProxy : T, Action<CreateExperimentResult>, T
	{
		private XmlTextReaderImpl reader; //Field offset: 0x10

		private Uri System.Xml.IDtdParserAdapter.BaseUri
		{
			 get { } //Length: 24
		}

		private int System.Xml.IDtdParserAdapter.CurrentPosition
		{
			 get { } //Length: 24
			 set { } //Length: 24
		}

		private int System.Xml.IDtdParserAdapter.EntityStackLength
		{
			 get { } //Length: 24
		}

		private bool System.Xml.IDtdParserAdapter.IsEntityEolNormalized
		{
			 get { } //Length: 24
		}

		private bool System.Xml.IDtdParserAdapter.IsEof
		{
			 get { } //Length: 24
		}

		private int System.Xml.IDtdParserAdapter.LineNo
		{
			 get { } //Length: 24
		}

		private int System.Xml.IDtdParserAdapter.LineStartPosition
		{
			 get { } //Length: 24
		}

		private IXmlNamespaceResolver System.Xml.IDtdParserAdapter.NamespaceResolver
		{
			 get { } //Length: 24
		}

		private XmlNameTable System.Xml.IDtdParserAdapter.NameTable
		{
			 get { } //Length: 24
		}

		private char[] System.Xml.IDtdParserAdapter.ParsingBuffer
		{
			 get { } //Length: 24
		}

		private int System.Xml.IDtdParserAdapter.ParsingBufferLength
		{
			 get { } //Length: 24
		}

		private bool System.Xml.IDtdParserAdapterV1.Namespaces
		{
			 get { } //Length: 24
		}

		private bool System.Xml.IDtdParserAdapterV1.Normalization
		{
			 get { } //Length: 24
		}

		private bool System.Xml.IDtdParserAdapterV1.V1CompatibilityMode
		{
			 get { } //Length: 24
		}

		private bool System.Xml.IDtdParserAdapterWithValidation.DtdValidation
		{
			 get { } //Length: 24
		}

		private IValidationEventHandling System.Xml.IDtdParserAdapterWithValidation.ValidationEventHandling
		{
			 get { } //Length: 24
		}

		internal DtdParserProxy(XmlTextReaderImpl reader) { }

		private Uri System.Xml.IDtdParserAdapter.get_BaseUri() { }

		private int System.Xml.IDtdParserAdapter.get_CurrentPosition() { }

		private int System.Xml.IDtdParserAdapter.get_EntityStackLength() { }

		private bool System.Xml.IDtdParserAdapter.get_IsEntityEolNormalized() { }

		private bool System.Xml.IDtdParserAdapter.get_IsEof() { }

		private int System.Xml.IDtdParserAdapter.get_LineNo() { }

		private int System.Xml.IDtdParserAdapter.get_LineStartPosition() { }

		private IXmlNamespaceResolver System.Xml.IDtdParserAdapter.get_NamespaceResolver() { }

		private XmlNameTable System.Xml.IDtdParserAdapter.get_NameTable() { }

		private char[] System.Xml.IDtdParserAdapter.get_ParsingBuffer() { }

		private int System.Xml.IDtdParserAdapter.get_ParsingBufferLength() { }

		private void System.Xml.IDtdParserAdapter.OnNewLine(int pos) { }

		private void System.Xml.IDtdParserAdapter.OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo) { }

		private void System.Xml.IDtdParserAdapter.OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo) { }

		private void System.Xml.IDtdParserAdapter.ParseComment(StringBuilder sb) { }

		private int System.Xml.IDtdParserAdapter.ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder) { }

		private int System.Xml.IDtdParserAdapter.ParseNumericCharRef(StringBuilder internalSubsetBuilder) { }

		private void System.Xml.IDtdParserAdapter.ParsePI(StringBuilder sb) { }

		private bool System.Xml.IDtdParserAdapter.PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId) { }

		private bool System.Xml.IDtdParserAdapter.PushEntity(IDtdEntityInfo entity, out int entityId) { }

		private bool System.Xml.IDtdParserAdapter.PushExternalSubset(string systemId, string publicId) { }

		private void System.Xml.IDtdParserAdapter.PushInternalDtd(string baseUri, string internalDtd) { }

		private int System.Xml.IDtdParserAdapter.ReadData() { }

		private void System.Xml.IDtdParserAdapter.set_CurrentPosition(int value) { }

		private void System.Xml.IDtdParserAdapter.Throw(Exception e) { }

		private bool System.Xml.IDtdParserAdapterV1.get_Namespaces() { }

		private bool System.Xml.IDtdParserAdapterV1.get_Normalization() { }

		private bool System.Xml.IDtdParserAdapterV1.get_V1CompatibilityMode() { }

		private bool System.Xml.IDtdParserAdapterWithValidation.get_DtdValidation() { }

		private IValidationEventHandling System.Xml.IDtdParserAdapterWithValidation.get_ValidationEventHandling() { }

	}

	private enum EntityExpandType : int
	{
		All = null,
		OnlyGeneral = null,
		OnlyCharacter = null,
	}

	private enum EntityType : int
	{
		CharacterDec = null,
		CharacterHex = null,
		CharacterNamed = null,
		Expanded = null,
		Skipped = null,
		FakeExpanded = null,
		Unexpanded = null,
		ExpandedInAttribute = null,
	}

	private enum IncrementalReadState : int
	{
		Text = null,
		StartTag = null,
		PI = null,
		CDATA = null,
		Comment = null,
		Attributes = null,
		AttributeValue = null,
		ReadData = null,
		EndElement = null,
		End = null,
		ReadValueChunk_OnCachedValue = null,
		ReadValueChunk_OnPartialValue = null,
		ReadContentAsBinary_OnCachedValue = null,
		ReadContentAsBinary_OnPartialValue = null,
		ReadContentAsBinary_End = null,
	}

	private enum InitInputType : int
	{
		UriString = null,
		Stream = null,
		TextReader = null,
		Invalid = null,
	}

	private class LaterInitParam
	{
		public bool useAsync; //Field offset: 0x10
		public Stream inputStream; //Field offset: 0x18
		public byte[] inputBytes; //Field offset: 0x20
		public int inputByteCount; //Field offset: 0x28
		public Uri inputbaseUri; //Field offset: 0x30
		public string inputUriStr; //Field offset: 0x38
		public XmlResolver inputUriResolver; //Field offset: 0x40
		public XmlParserContext inputContext; //Field offset: 0x48
		public TextReader inputTextReader; //Field offset: 0x50
		public InitInputType initType; //Field offset: 0x58

		public LaterInitParam() { }

	}

	private class NodeData : Action<CreateOrUpdateKongregateResponse>
	{
		private static NodeData s_None; //Field offset: 0x0
		internal XmlNodeType type; //Field offset: 0x10
		internal string localName; //Field offset: 0x18
		internal string prefix; //Field offset: 0x20
		internal string ns; //Field offset: 0x28
		internal string nameWPrefix; //Field offset: 0x30
		private string value; //Field offset: 0x38
		private char[] chars; //Field offset: 0x40
		private int valueStartPos; //Field offset: 0x48
		private int valueLength; //Field offset: 0x4C
		internal LineInfo lineInfo; //Field offset: 0x50
		internal LineInfo lineInfo2; //Field offset: 0x58
		internal char quoteChar; //Field offset: 0x60
		internal int depth; //Field offset: 0x64
		private bool isEmptyOrDefault; //Field offset: 0x68
		internal int entityId; //Field offset: 0x6C
		internal bool xmlContextPushed; //Field offset: 0x70
		internal NodeData nextAttrValueChunk; //Field offset: 0x78
		internal object schemaType; //Field offset: 0x80
		internal object typedValue; //Field offset: 0x88

		internal bool IsDefaultAttribute
		{
			 get { } //Length: 36
			 set { } //Length: 8
		}

		internal bool IsEmptyElement
		{
			 get { } //Length: 36
			 set { } //Length: 8
		}

		internal int LineNo
		{
			 get { } //Length: 8
		}

		internal int LinePos
		{
			 get { } //Length: 8
		}

		internal static NodeData None
		{
			 get { } //Length: 168
		}

		internal string StringValue
		{
			 get { } //Length: 72
		}

		internal bool ValueBuffered
		{
			 get { } //Length: 16
		}

		internal NodeData() { }

		internal void AdjustLineInfo(int valueOffset, bool isNormalized, ref LineInfo lineInfo) { }

		internal void Clear(XmlNodeType type) { }

		internal void ClearName() { }

		internal int CopyTo(int valueOffset, char[] buffer, int offset, int length) { }

		internal void CopyTo(int valueOffset, StringBuilder sb) { }

		internal int CopyToBinary(IncrementalReadDecoder decoder, int valueOffset) { }

		internal string CreateNameWPrefix(XmlNameTable nt) { }

		internal bool get_IsDefaultAttribute() { }

		internal bool get_IsEmptyElement() { }

		internal int get_LineNo() { }

		internal int get_LinePos() { }

		internal static NodeData get_None() { }

		internal string get_StringValue() { }

		internal bool get_ValueBuffered() { }

		internal string GetNameWPrefix(XmlNameTable nt) { }

		internal void OnBufferInvalidated() { }

		internal void set_IsDefaultAttribute(bool value) { }

		internal void set_IsEmptyElement(bool value) { }

		internal void SetLineInfo(int lineNo, int linePos) { }

		internal void SetLineInfo2(int lineNo, int linePos) { }

		internal void SetNamedNode(XmlNodeType type, string localName, string prefix, string nameWPrefix) { }

		internal void SetNamedNode(XmlNodeType type, string localName) { }

		internal void SetValue(string value) { }

		internal void SetValue(char[] chars, int startPos, int len) { }

		internal void SetValueNode(XmlNodeType type, char[] chars, int startPos, int len) { }

		internal void SetValueNode(XmlNodeType type, string value) { }

		private int System.IComparable.CompareTo(object obj) { }

		internal void TrimSpacesInValue() { }

	}

	private class NoNamespaceManager : XmlNamespaceManager
	{

		public override string DefaultNamespace
		{
			 get { } //Length: 24
		}

		public NoNamespaceManager() { }

		public override void AddNamespace(string prefix, string uri) { }

		public override string get_DefaultNamespace() { }

		public override IEnumerator GetEnumerator() { }

		public override IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

		public override string LookupNamespace(string prefix) { }

		public override string LookupPrefix(string uri) { }

		public override bool PopScope() { }

		public override void PushScope() { }

		public override void RemoveNamespace(string prefix, string uri) { }

	}

	private enum ParsingFunction : int
	{
		ElementContent = null,
		NoData = null,
		OpenUrl = null,
		SwitchToInteractive = null,
		SwitchToInteractiveXmlDecl = null,
		DocumentContent = null,
		MoveToElementContent = null,
		PopElementContext = null,
		PopEmptyElementContext = null,
		ResetAttributesRootLevel = null,
		Error = null,
		Eof = null,
		ReaderClosed = null,
		EntityReference = null,
		InIncrementalRead = null,
		FragmentAttribute = null,
		ReportEndEntity = null,
		AfterResolveEntityInContent = null,
		AfterResolveEmptyEntityInContent = null,
		XmlDeclarationFragment = null,
		GoToEof = null,
		PartialTextValue = null,
		InReadAttributeValue = null,
		InReadValueChunk = null,
		InReadContentAsBinary = null,
		InReadElementContentAsBinary = null,
	}

	private enum ParsingMode : int
	{
		Full = null,
		SkipNode = null,
		SkipContent = null,
	}

	private struct ParsingState
	{
		internal char[] chars; //Field offset: 0x0
		internal int charPos; //Field offset: 0x8
		internal int charsUsed; //Field offset: 0xC
		internal Encoding encoding; //Field offset: 0x10
		internal bool appendMode; //Field offset: 0x18
		internal Stream stream; //Field offset: 0x20
		internal Decoder decoder; //Field offset: 0x28
		internal byte[] bytes; //Field offset: 0x30
		internal int bytePos; //Field offset: 0x38
		internal int bytesUsed; //Field offset: 0x3C
		internal TextReader textReader; //Field offset: 0x40
		internal int lineNo; //Field offset: 0x48
		internal int lineStartPos; //Field offset: 0x4C
		internal string baseUriStr; //Field offset: 0x50
		internal Uri baseUri; //Field offset: 0x58
		internal bool isEof; //Field offset: 0x60
		internal bool isStreamEof; //Field offset: 0x61
		internal IDtdEntityInfo entity; //Field offset: 0x68
		internal int entityId; //Field offset: 0x70
		internal bool eolNormalized; //Field offset: 0x74
		internal bool entityResolvedManually; //Field offset: 0x75

		internal int LineNo
		{
			 get { } //Length: 8
		}

		internal int LinePos
		{
			 get { } //Length: 16
		}

		internal void Clear() { }

		internal void Close(bool closeInput) { }

		internal int get_LineNo() { }

		internal int get_LinePos() { }

	}

	private class XmlContext
	{
		internal XmlSpace xmlSpace; //Field offset: 0x10
		internal string xmlLang; //Field offset: 0x18
		internal string defaultNamespace; //Field offset: 0x20
		internal XmlContext previousContext; //Field offset: 0x28

		internal XmlContext() { }

		internal XmlContext(XmlContext previousContext) { }

	}

	private struct XmlEvent
	{
		private XmlEventType eventType; //Field offset: 0x0
		private string s1; //Field offset: 0x8
		private string s2; //Field offset: 0x10
		private string s3; //Field offset: 0x18
		private object o; //Field offset: 0x20

		public XmlEventType EventType
		{
			 get { } //Length: 8
		}

		public object Object
		{
			 get { } //Length: 8
		}

		public string String1
		{
			 get { } //Length: 8
		}

		public string String2
		{
			 get { } //Length: 8
		}

		public string String3
		{
			 get { } //Length: 8
		}

		public XmlEventType get_EventType() { }

		public object get_Object() { }

		public string get_String1() { }

		public string get_String2() { }

		public string get_String3() { }

		public void InitEvent(XmlEventType eventType) { }

		public void InitEvent(XmlEventType eventType, string s1) { }

		public void InitEvent(XmlEventType eventType, string s1, string s2) { }

		public void InitEvent(XmlEventType eventType, string s1, string s2, string s3) { }

		public void InitEvent(XmlEventType eventType, string s1, string s2, string s3, object o) { }

		public void InitEvent(XmlEventType eventType, object o) { }

	}

	private readonly bool useAsync; //Field offset: 0x10
	private LaterInitParam laterInitParam; //Field offset: 0x18
	private XmlCharType xmlCharType; //Field offset: 0x20
	private ParsingState ps; //Field offset: 0x28
	private ParsingFunction parsingFunction; //Field offset: 0xA0
	private ParsingFunction nextParsingFunction; //Field offset: 0xA4
	private ParsingFunction nextNextParsingFunction; //Field offset: 0xA8
	private NodeData[] nodes; //Field offset: 0xB0
	private NodeData curNode; //Field offset: 0xB8
	private int index; //Field offset: 0xC0
	private int curAttrIndex; //Field offset: 0xC4
	private int attrCount; //Field offset: 0xC8
	private int attrHashtable; //Field offset: 0xCC
	private int attrDuplWalkCount; //Field offset: 0xD0
	private bool attrNeedNamespaceLookup; //Field offset: 0xD4
	private bool fullAttrCleanup; //Field offset: 0xD5
	private NodeData[] attrDuplSortingArray; //Field offset: 0xD8
	private XmlNameTable nameTable; //Field offset: 0xE0
	private bool nameTableFromSettings; //Field offset: 0xE8
	private XmlResolver xmlResolver; //Field offset: 0xF0
	private string url; //Field offset: 0xF8
	private bool normalize; //Field offset: 0x100
	private bool supportNamespaces; //Field offset: 0x101
	private WhitespaceHandling whitespaceHandling; //Field offset: 0x104
	private DtdProcessing dtdProcessing; //Field offset: 0x108
	private EntityHandling entityHandling; //Field offset: 0x10C
	private bool ignorePIs; //Field offset: 0x110
	private bool ignoreComments; //Field offset: 0x111
	private bool checkCharacters; //Field offset: 0x112
	private int lineNumberOffset; //Field offset: 0x114
	private int linePositionOffset; //Field offset: 0x118
	private bool closeInput; //Field offset: 0x11C
	private long maxCharactersInDocument; //Field offset: 0x120
	private long maxCharactersFromEntities; //Field offset: 0x128
	private bool v1Compat; //Field offset: 0x130
	private XmlNamespaceManager namespaceManager; //Field offset: 0x138
	private string lastPrefix; //Field offset: 0x140
	private XmlContext xmlContext; //Field offset: 0x148
	private ParsingState[] parsingStatesStack; //Field offset: 0x150
	private int parsingStatesStackTop; //Field offset: 0x158
	private string reportedBaseUri; //Field offset: 0x160
	private Encoding reportedEncoding; //Field offset: 0x168
	private IDtdInfo dtdInfo; //Field offset: 0x170
	private XmlNodeType fragmentType; //Field offset: 0x178
	private XmlParserContext fragmentParserContext; //Field offset: 0x180
	private bool fragment; //Field offset: 0x188
	private IncrementalReadDecoder incReadDecoder; //Field offset: 0x190
	private IncrementalReadState incReadState; //Field offset: 0x198
	private LineInfo incReadLineInfo; //Field offset: 0x19C
	private BinHexDecoder binHexDecoder; //Field offset: 0x1A8
	private Base64Decoder base64Decoder; //Field offset: 0x1B0
	private int incReadDepth; //Field offset: 0x1B8
	private int incReadLeftStartPos; //Field offset: 0x1BC
	private int incReadLeftEndPos; //Field offset: 0x1C0
	private int attributeValueBaseEntityId; //Field offset: 0x1C4
	private bool emptyEntityInAttributeResolved; //Field offset: 0x1C8
	private IValidationEventHandling validationEventHandling; //Field offset: 0x1D0
	private OnDefaultAttributeUseDelegate onDefaultAttributeUse; //Field offset: 0x1D8
	private bool validatingReaderCompatFlag; //Field offset: 0x1E0
	private bool addDefaultAttributesAndNormalize; //Field offset: 0x1E1
	private StringBuilder stringBuilder; //Field offset: 0x1E8
	private bool rootElementParsed; //Field offset: 0x1F0
	private bool standalone; //Field offset: 0x1F1
	private int nextEntityId; //Field offset: 0x1F4
	private ParsingMode parsingMode; //Field offset: 0x1F8
	private ReadState readState; //Field offset: 0x1FC
	private IDtdEntityInfo lastEntity; //Field offset: 0x200
	private bool afterResetState; //Field offset: 0x208
	private int documentStartBytePos; //Field offset: 0x20C
	private int readValueOffset; //Field offset: 0x210
	private long charactersInDocument; //Field offset: 0x218
	private long charactersFromEntities; //Field offset: 0x220
	private Dictionary<IDtdEntityInfo, IDtdEntityInfo> currentEntities; //Field offset: 0x228
	private bool disableUndeclaredEntityCheck; //Field offset: 0x230
	private XmlReader outerReader; //Field offset: 0x238
	private bool xmlResolverIsSet; //Field offset: 0x240
	private string Xml; //Field offset: 0x248
	private string XmlNs; //Field offset: 0x250
	private Task<Tuple<int, int, int, bool>> parseText_dummyTask; //Field offset: 0x258

	public override int AttributeCount
	{
		 get { } //Length: 8
	}

	public override string BaseURI
	{
		 get { } //Length: 8
	}

	public override bool CanReadBinaryContent
	{
		 get { } //Length: 8
	}

	public override bool CanReadValueChunk
	{
		 get { } //Length: 8
	}

	public override bool CanResolveEntity
	{
		 get { } //Length: 8
	}

	public override int Depth
	{
		 get { } //Length: 24
	}

	internal bool DisableUndeclaredEntityCheck
	{
		 set { } //Length: 8
	}

	internal override IDtdInfo DtdInfo
	{
		 get { } //Length: 8
	}

	internal Uri DtdParserProxy_BaseUri
	{
		 get { } //Length: 180
	}

	internal int DtdParserProxy_CurrentPosition
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool DtdParserProxy_DtdValidation
	{
		 get { } //Length: 16
	}

	internal int DtdParserProxy_EntityStackLength
	{
		 get { } //Length: 12
	}

	internal bool DtdParserProxy_IsEntityEolNormalized
	{
		 get { } //Length: 8
	}

	internal bool DtdParserProxy_IsEof
	{
		 get { } //Length: 8
	}

	internal int DtdParserProxy_LineNo
	{
		 get { } //Length: 8
	}

	internal int DtdParserProxy_LineStartPosition
	{
		 get { } //Length: 8
	}

	internal IXmlNamespaceResolver DtdParserProxy_NamespaceResolver
	{
		 get { } //Length: 8
	}

	internal bool DtdParserProxy_Namespaces
	{
		 get { } //Length: 8
	}

	internal XmlNameTable DtdParserProxy_NameTable
	{
		 get { } //Length: 8
	}

	internal bool DtdParserProxy_Normalization
	{
		 get { } //Length: 8
	}

	internal char[] DtdParserProxy_ParsingBuffer
	{
		 get { } //Length: 8
	}

	internal int DtdParserProxy_ParsingBufferLength
	{
		 get { } //Length: 8
	}

	internal bool DtdParserProxy_V1CompatibilityMode
	{
		 get { } //Length: 8
	}

	internal IValidationEventHandling DtdParserProxy_ValidationEventHandling
	{
		 get { } //Length: 8
	}

	private bool DtdValidation
	{
		 get { } //Length: 16
	}

	internal EntityHandling EntityHandling
	{
		 set { } //Length: 124
	}

	public override bool EOF
	{
		 get { } //Length: 16
	}

	internal XmlNodeType FragmentType
	{
		 get { } //Length: 8
	}

	private bool InAttributeValueIterator
	{
		 get { } //Length: 36
	}

	private bool InEntity
	{
		 get { } //Length: 16
	}

	internal object InternalSchemaType
	{
		 set { } //Length: 24
	}

	internal object InternalTypedValue
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override bool IsDefault
	{
		 get { } //Length: 24
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 24
	}

	private bool IsResolverNull
	{
		 get { } //Length: 64
	}

	internal bool IsResolverSet
	{
		 get { } //Length: 8
	}

	public int LineNumber
	{
		 get { } //Length: 24
	}

	public int LinePosition
	{
		 get { } //Length: 24
	}

	public override string LocalName
	{
		 get { } //Length: 24
	}

	public override string Name
	{
		 get { } //Length: 32
	}

	internal override XmlNamespaceManager NamespaceManager
	{
		 get { } //Length: 8
	}

	internal bool Namespaces
	{
		 get { } //Length: 8
		 set { } //Length: 500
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

	internal bool Normalization
	{
		 get { } //Length: 8
		 set { } //Length: 284
	}

	internal OnDefaultAttributeUseDelegate OnDefaultAttributeUse
	{
		 set { } //Length: 16
	}

	internal XmlReader OuterReader
	{
		 set { } //Length: 16
	}

	public override string Prefix
	{
		 get { } //Length: 24
	}

	public override char QuoteChar
	{
		 get { } //Length: 44
	}

	public override ReadState ReadState
	{
		 get { } //Length: 8
	}

	public override XmlReaderSettings Settings
	{
		 get { } //Length: 372
	}

	internal bool StandAlone
	{
		 get { } //Length: 8
	}

	internal bool V1Compat
	{
		 get { } //Length: 8
	}

	internal IValidationEventHandling ValidationEventHandling
	{
		 set { } //Length: 16
	}

	public override string Value
	{
		 get { } //Length: 72
	}

	internal WhitespaceHandling WhitespaceHandling
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public override string XmlLang
	{
		 get { } //Length: 24
	}

	internal XmlResolver XmlResolver
	{
		 set { } //Length: 136
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 24
	}

	internal bool XmlValidatingReaderCompatibilityMode
	{
		 set { } //Length: 216
	}

	internal XmlTextReaderImpl(XmlNameTable nt) { }

	private XmlTextReaderImpl(XmlResolver resolver, XmlReaderSettings settings, XmlParserContext context) { }

	internal XmlTextReaderImpl(Stream input) { }

	internal XmlTextReaderImpl(string url, Stream input, XmlNameTable nt) { }

	internal XmlTextReaderImpl(TextReader input) { }

	internal XmlTextReaderImpl(TextReader input, XmlNameTable nt) { }

	internal XmlTextReaderImpl(string url, TextReader input, XmlNameTable nt) { }

	internal XmlTextReaderImpl(string xmlFragment, XmlNodeType fragType, XmlParserContext context) { }

	internal XmlTextReaderImpl(string xmlFragment, XmlParserContext context) { }

	internal XmlTextReaderImpl(string xmlFragment, XmlParserContext context, XmlReaderSettings settings) { }

	internal XmlTextReaderImpl(Stream stream, byte[] bytes, int byteCount, XmlReaderSettings settings, Uri baseUri, string baseUriStr, XmlParserContext context, bool closeInput) { }

	internal XmlTextReaderImpl(TextReader input, XmlReaderSettings settings, string baseUriStr, XmlParserContext context) { }

	private NodeData AddAttribute(int endNamePos, int colonPos) { }

	private NodeData AddAttribute(string localName, string prefix, string nameWPrefix) { }

	private void AddAttributeChunkToList(NodeData attr, NodeData chunk, ref NodeData lastChunk) { }

	private NodeData AddAttributeNoChecks(string name, int attrDepth) { }

	private bool AddDefaultAttributeDtd(IDtdDefaultAttributeInfo defAttrInfo, bool definedInDtd, NodeData[] nameSortedNodeData) { }

	private NodeData AddDefaultAttributeInternal(string localName, string ns, string prefix, string value, int lineNo, int linePos, int valueLineNo, int valueLinePos, bool isXmlAttribute) { }

	internal bool AddDefaultAttributeNonDtd(SchemaAttDef attrDef) { }

	private void AddDefaultAttributesAndNormalize() { }

	private void AddNamespace(string prefix, string uri, NodeData attr) { }

	private NodeData AddNode(int nodeIndex, int nodeDepth) { }

	internal static void AdjustLineInfo(string str, int startPos, int endPos, bool isNormalized, ref LineInfo lineInfo) { }

	internal static void AdjustLineInfo(char* pChars, int length, bool isNormalized, ref LineInfo lineInfo) { }

	internal static void AdjustLineInfo(char[] chars, int startPos, int endPos, bool isNormalized, ref LineInfo lineInfo) { }

	private NodeData AllocNode(int nodeIndex, int nodeDepth) { }

	private void AttributeDuplCheck() { }

	private void AttributeNamespaceLookup() { }

	internal static void BlockCopy(byte[] src, int srcOffset, byte[] dst, int dstOffset, int count) { }

	internal static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count) { }

	internal void ChangeCurrentNodeType(XmlNodeType newNodeType) { }

	private Encoding CheckEncoding(string newEncodingName) { }

	internal void Close(bool closeInput) { }

	public override void Close() { }

	private Encoding DetectEncoding() { }

	internal void DtdParserProxy_OnNewLine(int pos) { }

	internal void DtdParserProxy_OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo) { }

	internal void DtdParserProxy_OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo) { }

	internal void DtdParserProxy_ParseComment(StringBuilder sb) { }

	internal int DtdParserProxy_ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder) { }

	internal int DtdParserProxy_ParseNumericCharRef(StringBuilder internalSubsetBuilder) { }

	internal void DtdParserProxy_ParsePI(StringBuilder sb) { }

	internal bool DtdParserProxy_PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId) { }

	internal bool DtdParserProxy_PushEntity(IDtdEntityInfo entity, out int entityId) { }

	internal bool DtdParserProxy_PushExternalSubset(string systemId, string publicId) { }

	internal void DtdParserProxy_PushInternalDtd(string baseUri, string internalDtd) { }

	internal int DtdParserProxy_ReadData() { }

	internal void DtdParserProxy_Throw(Exception e) { }

	private int EatWhitespaces(StringBuilder sb) { }

	private void ElementNamespaceLookup() { }

	private void FinishAttributeValueIterator() { }

	private void FinishIncrementalRead() { }

	private void FinishInit() { }

	private void FinishInitStream() { }

	private void FinishInitTextReader() { }

	private void FinishInitUriString() { }

	private void FinishOtherValueIterator() { }

	private void FinishPartialValue() { }

	private void FinishReadContentAsBinary() { }

	private void FinishReadElementContentAsBinary() { }

	private void FinishReadValueChunk() { }

	private void FullAttributeCleanup() { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override bool get_CanReadBinaryContent() { }

	public override bool get_CanReadValueChunk() { }

	public override bool get_CanResolveEntity() { }

	public override int get_Depth() { }

	internal override IDtdInfo get_DtdInfo() { }

	internal Uri get_DtdParserProxy_BaseUri() { }

	internal int get_DtdParserProxy_CurrentPosition() { }

	internal bool get_DtdParserProxy_DtdValidation() { }

	internal int get_DtdParserProxy_EntityStackLength() { }

	internal bool get_DtdParserProxy_IsEntityEolNormalized() { }

	internal bool get_DtdParserProxy_IsEof() { }

	internal int get_DtdParserProxy_LineNo() { }

	internal int get_DtdParserProxy_LineStartPosition() { }

	internal IXmlNamespaceResolver get_DtdParserProxy_NamespaceResolver() { }

	internal bool get_DtdParserProxy_Namespaces() { }

	internal XmlNameTable get_DtdParserProxy_NameTable() { }

	internal bool get_DtdParserProxy_Normalization() { }

	internal char[] get_DtdParserProxy_ParsingBuffer() { }

	internal int get_DtdParserProxy_ParsingBufferLength() { }

	internal bool get_DtdParserProxy_V1CompatibilityMode() { }

	internal IValidationEventHandling get_DtdParserProxy_ValidationEventHandling() { }

	private bool get_DtdValidation() { }

	public override bool get_EOF() { }

	internal XmlNodeType get_FragmentType() { }

	private bool get_InAttributeValueIterator() { }

	private bool get_InEntity() { }

	internal object get_InternalTypedValue() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	private bool get_IsResolverNull() { }

	internal bool get_IsResolverSet() { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	internal override XmlNamespaceManager get_NamespaceManager() { }

	internal bool get_Namespaces() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	internal bool get_Normalization() { }

	public override string get_Prefix() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	public override XmlReaderSettings get_Settings() { }

	internal bool get_StandAlone() { }

	internal bool get_V1Compat() { }

	public override string get_Value() { }

	internal WhitespaceHandling get_WhitespaceHandling() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(string name) { }

	public override string GetAttribute(string localName, string namespaceURI) { }

	public override string GetAttribute(int i) { }

	private int GetChars(int maxCharsCount) { }

	private int GetIndexOfAttributeWithoutPrefix(string name) { }

	private int GetIndexOfAttributeWithPrefix(string name) { }

	internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	internal XmlResolver GetResolver() { }

	private XmlResolver GetTempResolver() { }

	private XmlNodeType GetTextNodeType(int orChars) { }

	private XmlNodeType GetWhitespaceType() { }

	private bool HandleEntityEnd(bool checkEntityNesting) { }

	private EntityType HandleEntityReference(bool isInAttributeValue, EntityExpandType expandType, out int charRefEndPos) { }

	private EntityType HandleGeneralEntityReference(string name, bool isInAttributeValue, bool pushFakeEntityIfNullResolver, int entityStartLinePos) { }

	public bool HasLineInfo() { }

	private int IncrementalRead() { }

	private void InitBase64Decoder() { }

	private void InitBinHexDecoder() { }

	private void InitFragmentReader(XmlNodeType fragmentType, XmlParserContext parserContext, bool allowXmlDeclFragment) { }

	private bool InitReadContentAsBinary() { }

	private void InitStreamInput(Stream stream, Encoding encoding) { }

	private void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, Encoding encoding) { }

	private void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, byte[] bytes, int byteCount, Encoding encoding) { }

	private void InitStreamInput(string baseUriStr, Stream stream, Encoding encoding) { }

	private void InitStreamInput(Uri baseUri, Stream stream, Encoding encoding) { }

	private void InitStringInput(string baseUriStr, Encoding originalEncoding, string str) { }

	private void InitTextReaderInput(string baseUriStr, TextReader input) { }

	private void InitTextReaderInput(string baseUriStr, Uri baseUri, TextReader input) { }

	private void InvalidCharRecovery(ref int bytesCount, out int charsCount) { }

	private string LookupNamespace(NodeData node) { }

	public override string LookupNamespace(string prefix) { }

	internal string LookupPrefix(string namespaceName) { }

	internal void MoveOffEntityReference() { }

	public override bool MoveToAttribute(string name) { }

	public override void MoveToAttribute(int i) { }

	public override bool MoveToAttribute(string localName, string namespaceURI) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	private bool MoveToNextContentNode(bool moveIfOnContentNode) { }

	private void OnDefaultNamespaceDecl(NodeData attr) { }

	private void OnEof() { }

	private void OnNamespaceDecl(NodeData attr) { }

	private void OnNewLine(int pos) { }

	private void OnXmlReservedAttribute(NodeData attr) { }

	private bool OpenAndPush(Uri uri) { }

	private void OpenUrl() { }

	private void OpenUrlDelegate(object xmlResolver) { }

	private void ParseAttributes() { }

	private bool ParseAttributeValueChunk() { }

	private void ParseAttributeValueSlow(int curPos, char quoteChar, NodeData attr) { }

	private void ParseCData() { }

	private bool ParseCDataOrComment(XmlNodeType type, out int outStartPos, out int outEndPos) { }

	private void ParseCDataOrComment(XmlNodeType type) { }

	private int ParseCharRefInline(int startPos, out int charCount, out EntityType entityType) { }

	private bool ParseComment() { }

	private bool ParseDoctypeDecl() { }

	private bool ParseDocumentContent() { }

	private void ParseDtd() { }

	private void ParseDtdFromParserContext() { }

	private void ParseElement() { }

	private bool ParseElementContent() { }

	private void ParseEndElement() { }

	private string ParseEntityName() { }

	private void ParseEntityReference() { }

	private bool ParseFragmentAttribute() { }

	private int ParseName() { }

	private int ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder) { }

	private int ParseNamedCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder) { }

	private int ParseNumericCharRef(bool expand, StringBuilder internalSubsetBuilder, out EntityType entityType) { }

	private int ParseNumericCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder, out int charCount, out EntityType entityType) { }

	private bool ParsePI() { }

	private bool ParsePI(StringBuilder piInDtdStringBuilder) { }

	private bool ParsePIValue(out int outStartPos, out int outEndPos) { }

	private int ParseQName(out int colonPos) { }

	private int ParseQName(bool isQName, int startOffset, out int colonPos) { }

	private bool ParseRootLevelWhitespace() { }

	private bool ParseText() { }

	private bool ParseText(out int startPos, out int endPos, ref int outOrChars) { }

	private string ParseUnexpectedToken() { }

	private string ParseUnexpectedToken(int pos) { }

	private bool ParseXmlDeclaration(bool isTextDecl) { }

	private void ParseXmlDeclarationFragment() { }

	private void PopElementContext() { }

	private void PopEntity() { }

	private void PopParsingState() { }

	private void PopXmlContext() { }

	private void ProcessDtdFromParserContext(XmlParserContext context) { }

	private bool PushExternalEntity(IDtdEntityInfo entity) { }

	private void PushExternalEntityOrSubset(string publicId, string systemId, Uri baseUri, string entityName) { }

	private void PushInternalEntity(IDtdEntityInfo entity) { }

	private void PushParsingState() { }

	private void PushXmlContext() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	public override int ReadContentAsBase64(byte[] buffer, int index, int count) { }

	private int ReadContentAsBinary(byte[] buffer, int index, int count) { }

	public override int ReadContentAsBinHex(byte[] buffer, int index, int count) { }

	private int ReadData() { }

	private bool ReadDataInName(ref int pos) { }

	public override string ReadString() { }

	public override int ReadValueChunk(char[] buffer, int index, int count) { }

	private void RegisterConsumedCharacters(long characters, bool inEntityReference) { }

	private void RegisterEntity(IDtdEntityInfo entity) { }

	private void ResetAttributes() { }

	public override void ResolveEntity() { }

	private void ReThrow(Exception e, int lineNo, int linePos) { }

	private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException exception) { }

	private void SendValidationEvent(XmlSeverityType severity, string code, string arg, int lineNo, int linePos) { }

	internal void set_DisableUndeclaredEntityCheck(bool value) { }

	internal void set_DtdParserProxy_CurrentPosition(int value) { }

	internal void set_EntityHandling(EntityHandling value) { }

	internal void set_InternalSchemaType(object value) { }

	internal void set_InternalTypedValue(object value) { }

	internal void set_Namespaces(bool value) { }

	internal void set_Normalization(bool value) { }

	internal void set_OnDefaultAttributeUse(OnDefaultAttributeUseDelegate value) { }

	internal void set_OuterReader(XmlReader value) { }

	internal void set_ValidationEventHandling(IValidationEventHandling value) { }

	internal void set_WhitespaceHandling(WhitespaceHandling value) { }

	internal void set_XmlResolver(XmlResolver value) { }

	internal void set_XmlValidatingReaderCompatibilityMode(bool value) { }

	internal void SetDtdInfo(IDtdInfo newDtdInfo) { }

	private void SetErrorState() { }

	private void SetupEncoding(Encoding encoding) { }

	private void SetupEndEntityNodeInAttribute() { }

	private void SetupEndEntityNodeInContent() { }

	private void SetupFromParserContext(XmlParserContext context, XmlReaderSettings settings) { }

	private void SetupReadContentAsBinaryState(ParsingFunction inReadBinaryFunction) { }

	private void ShiftBuffer(int sourcePos, int destPos, int count) { }

	public override void Skip() { }

	private void SkipDtd() { }

	private void SkipPartialTextValue() { }

	private void SkipPublicOrSystemIdLiteral() { }

	private void SkipUntil(char stopChar, bool recognizeLiterals) { }

	internal static string StripSpaces(string value) { }

	internal static void StripSpaces(char[] value, int index, ref int len) { }

	private void SwitchEncoding(Encoding newEncoding) { }

	private void SwitchEncodingToUTF8() { }

	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	private void Throw(int pos, string res, string[] args) { }

	private void Throw(int pos, string res) { }

	private void Throw(string res) { }

	private void Throw(string res, int lineNo, int linePos) { }

	private void Throw(string res, string arg) { }

	private void Throw(string res, string arg, int lineNo, int linePos) { }

	private void Throw(int pos, string res, string arg) { }

	private void Throw(string res, string[] args) { }

	private void Throw(string res, string arg, Exception innerException) { }

	private void Throw(string res, string[] args, Exception innerException) { }

	private void Throw(Exception e) { }

	private void ThrowExpectingWhitespace(int pos) { }

	private void ThrowInvalidChar(char[] data, int length, int invCharPos) { }

	private void ThrowTagMismatch(NodeData startTag) { }

	private void ThrowUnclosedElements() { }

	private void ThrowUnexpectedToken(int pos, string expectedToken) { }

	private void ThrowUnexpectedToken(string expectedToken1) { }

	private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2) { }

	private void ThrowUnexpectedToken(string expectedToken1, string expectedToken2) { }

	private void ThrowWithoutLineInfo(string res, string arg) { }

	private void ThrowWithoutLineInfo(string res, string[] args, Exception innerException) { }

	private void ThrowWithoutLineInfo(string res) { }

	private void UnDecodeChars() { }

	private void UnregisterEntity() { }

	private bool UriEqual(Uri uri1, string uri1Str, string uri2Str, XmlResolver resolver) { }

	private bool ZeroEndingStream(int pos) { }

}

