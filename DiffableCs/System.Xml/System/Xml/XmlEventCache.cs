namespace System.Xml;

internal sealed class XmlEventCache : XmlRawWriter
{
	private delegate HashCodeOfStringDelegate
	{

		public HashCodeOfStringDelegate(object object, nint method) { }

		public virtual int Invoke(string s, int sLen, long additionalEntropy) { }

	}

	private enum XmlEventType : int
	{
		Unknown = null,
		DocType = null,
		StartElem = null,
		StartAttr = null,
		EndAttr = null,
		CData = null,
		Comment = null,
		PI = null,
		Whitespace = null,
		String = null,
		Raw = null,
		EntRef = null,
		CharEnt = null,
		SurrCharEnt = null,
		Base64 = null,
		BinHex = null,
		XmlDecl1 = null,
		XmlDecl2 = null,
		StartContent = null,
		EndElem = null,
		FullEndElem = null,
		Nmsp = null,
		EndBase64 = null,
		Close = null,
		Flush = null,
		Dispose = null,
	}

	private List<XmlEvent[]> pages; //Field offset: 0x28
	private XmlEvent[] pageCurr; //Field offset: 0x30
	private int pageSize; //Field offset: 0x38
	private bool hasRootNode; //Field offset: 0x3C
	private StringConcat singleText; //Field offset: 0x40
	private string baseUri; //Field offset: 0x78

	public XmlEventCache(string baseUri, bool hasRootNode) { }

	private void AddEvent(XmlEventType eventType, object o) { }

	private void AddEvent(XmlEventType eventType, string s1, string s2, string s3, object o) { }

	private void AddEvent(XmlEventType eventType, string s1, string s2, string s3) { }

	private void AddEvent(XmlEventType eventType, string s1, string s2) { }

	private void AddEvent(XmlEventType eventType, string s1) { }

	private void AddEvent(XmlEventType eventType) { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	public void EndEvents() { }

	public void EventsToWriter(XmlWriter writer) { }

	public override void Flush() { }

	private int NewEvent() { }

	internal override void StartElementContent() { }

	private static byte[] ToBytes(byte[] buffer, int index, int count) { }

	public override void WriteBase64(byte[] buffer, int index, int count) { }

	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public override void WriteEndAttribute() { }

	internal override void WriteEndBase64() { }

	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	public override void WriteEntityRef(string name) { }

	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteRaw(string data) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteValue(string value) { }

	public override void WriteValue(object value) { }

	public override void WriteWhitespace(string ws) { }

	internal override void WriteXmlDeclaration(string xmldecl) { }

	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

}

