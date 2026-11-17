namespace System.Xml.Linq;

public abstract class XContainer : XNode
{
	private sealed class ContentReader
	{
		private readonly NamespaceCache _eCache; //Field offset: 0x10
		private readonly NamespaceCache _aCache; //Field offset: 0x20
		private readonly IXmlLineInfo _lineInfo; //Field offset: 0x30
		private XContainer _currentContainer; //Field offset: 0x38
		private string _baseUri; //Field offset: 0x40

		public ContentReader(XContainer rootContainer) { }

		public ContentReader(XContainer rootContainer, XmlReader r, LoadOptions o) { }

		public bool ReadContentFrom(XContainer rootContainer, XmlReader r) { }

		public bool ReadContentFrom(XContainer rootContainer, XmlReader r, LoadOptions o) { }

	}

	internal object content; //Field offset: 0x28

	public XNode LastNode
	{
		 get { } //Length: 328
	}

	internal XContainer() { }

	internal XContainer(XContainer other) { }

	public void Add(object content) { }

	internal virtual void AddAttribute(XAttribute a) { }

	internal virtual void AddAttributeSkipNotify(XAttribute a) { }

	internal void AddContentSkipNotify(object content) { }

	internal void AddNode(XNode n) { }

	internal void AddNodeSkipNotify(XNode n) { }

	internal void AddString(string s) { }

	internal void AddStringSkipNotify(string s) { }

	internal void AppendNode(XNode n) { }

	internal void AppendNodeSkipNotify(XNode n) { }

	internal override void AppendText(StringBuilder sb) { }

	internal void ConvertTextToNode() { }

	public XNode get_LastNode() { }

	internal static string GetStringValue(object value) { }

	[IteratorStateMachine(typeof(<Nodes>d__18))]
	public IEnumerable<XNode> Nodes() { }

	internal void ReadContentFrom(XmlReader r) { }

	internal void ReadContentFrom(XmlReader r, LoadOptions o) { }

	internal void RemoveNode(XNode n) { }

	public void RemoveNodes() { }

	private void RemoveNodesSkipNotify() { }

	internal virtual void ValidateNode(XNode node, XNode previous) { }

	internal virtual void ValidateString(string s) { }

	internal void WriteContentTo(XmlWriter writer) { }

}

