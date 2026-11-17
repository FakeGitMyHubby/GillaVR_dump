namespace System.Xml;

internal class XmlEncodedRawTextWriter : XmlRawWriter
{
	private readonly bool useAsync; //Field offset: 0x28
	protected byte[] bufBytes; //Field offset: 0x30
	protected Stream stream; //Field offset: 0x38
	protected Encoding encoding; //Field offset: 0x40
	protected XmlCharType xmlCharType; //Field offset: 0x48
	protected int bufPos; //Field offset: 0x50
	protected int textPos; //Field offset: 0x54
	protected int contentPos; //Field offset: 0x58
	protected int cdataPos; //Field offset: 0x5C
	protected int attrEndPos; //Field offset: 0x60
	protected int bufLen; //Field offset: 0x64
	protected bool writeToNull; //Field offset: 0x68
	protected bool hadDoubleBracket; //Field offset: 0x69
	protected bool inAttributeValue; //Field offset: 0x6A
	protected int bufBytesUsed; //Field offset: 0x6C
	protected char[] bufChars; //Field offset: 0x70
	protected Encoder encoder; //Field offset: 0x78
	protected TextWriter writer; //Field offset: 0x80
	protected bool trackTextContent; //Field offset: 0x88
	protected bool inTextContent; //Field offset: 0x89
	private int lastMarkPos; //Field offset: 0x8C
	private int[] textContentMarks; //Field offset: 0x90
	private CharEntityEncoderFallback charEntityFallback; //Field offset: 0x98
	protected NewLineHandling newLineHandling; //Field offset: 0xA0
	protected bool closeOutput; //Field offset: 0xA4
	protected bool omitXmlDeclaration; //Field offset: 0xA5
	protected string newLineChars; //Field offset: 0xA8
	protected bool checkCharacters; //Field offset: 0xB0
	protected XmlStandalone standalone; //Field offset: 0xB4
	protected XmlOutputMethod outputMethod; //Field offset: 0xB8
	protected bool autoXmlDeclaration; //Field offset: 0xBC
	protected bool mergeCDataSections; //Field offset: 0xBD

	internal override bool SupportsNamespaceDeclarationInChunks
	{
		 get { } //Length: 8
	}

	protected XmlEncodedRawTextWriter(XmlWriterSettings settings) { }

	public XmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) { }

	public XmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) { }

	protected static char* AmpEntity(char* pDst) { }

	protected static char* CarriageReturnEntity(char* pDst) { }

	protected void ChangeTextContentMark(bool value) { }

	private static char* CharEntity(char* pDst, char ch) { }

	public override void Close() { }

	internal void EncodeChar(ref char* pSrc, char* pSrcEnd, ref char* pDst) { }

	private void EncodeChars(int startOffset, int endOffset, bool writeAllToStream) { }

	private static char* EncodeSurrogate(char* pSrc, char* pSrcEnd, char* pDst) { }

	public override void Flush() { }

	protected virtual void FlushBuffer() { }

	private void FlushEncoder() { }

	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	private void GrowTextContentMarks() { }

	protected static char* GtEntity(char* pDst) { }

	private char* InvalidXmlChar(int ch, char* pDst, bool entitize) { }

	protected static char* LineFeedEntity(char* pDst) { }

	protected static char* LtEntity(char* pDst) { }

	protected static char* QuoteEntity(char* pDst) { }

	protected static char* RawEndCData(char* pDst) { }

	protected static char* RawStartCData(char* pDst) { }

	protected void RawText(char* pSrcBegin, char* pSrcEnd) { }

	protected void RawText(string s) { }

	internal override void StartElementContent() { }

	protected static char* TabEntity(char* pDst) { }

	protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace) { }

	protected void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd) { }

	public override void WriteCData(string text) { }

	protected void WriteCDataSection(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	protected void WriteCommentOrPi(string text, int stopChar) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	protected void WriteElementTextBlock(char* pSrc, char* pSrcEnd) { }

	public override void WriteEndAttribute() { }

	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	internal override void WriteEndNamespaceDeclaration() { }

	public override void WriteEntityRef(string name) { }

	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	internal override void WriteNamespaceDeclaration(string prefix, string namespaceName) { }

	protected char* WriteNewLine(char* pDst) { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteRaw(string data) { }

	protected void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	internal override void WriteStartNamespaceDeclaration(string prefix) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteWhitespace(string ws) { }

	internal override void WriteXmlDeclaration(string xmldecl) { }

	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

}

