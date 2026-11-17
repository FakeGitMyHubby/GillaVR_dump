namespace System.Xml.Linq;

[XmlSchemaProvider(null, IsAny = True)]
[XmlTypeConvertor("ConvertForAssignment")]
public class XElement : XContainer, IEquatable<TKey>
{
	[CompilerGenerated]
	private sealed class <Nodes>d__18 : IEquatable<TKey>, T, IEquatable<T>, T, IEquatable<T>
	{
		private int <>1__state; //Field offset: 0x10
		private XNode <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public XContainer <>4__this; //Field offset: 0x28
		private XNode <n>5__2; //Field offset: 0x30

		private XNode System.Collections.Generic.IEnumerator<System.Xml.Linq.XNode>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Nodes>d__18(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<XNode> System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode>.GetEnumerator() { }

		[DebuggerHidden]
		private XNode System.Collections.Generic.IEnumerator<System.Xml.Linq.XNode>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal XName name; //Field offset: 0x30
	internal XAttribute lastAttr; //Field offset: 0x38

	public bool HasAttributes
	{
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public XName Name
	{
		 get { } //Length: 8
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 112
		 set { } //Length: 116
	}

	public XElement(XName name) { }

	public XElement(XElement other) { }

	public XElement(XStreamingElement other) { }

	internal override void AddAttribute(XAttribute a) { }

	internal override void AddAttributeSkipNotify(XAttribute a) { }

	internal void AppendAttribute(XAttribute a) { }

	internal void AppendAttributeSkipNotify(XAttribute a) { }

	public XAttribute Attribute(XName name) { }

	public IEnumerable<XAttribute> Attributes() { }

	internal override XNode CloneNode() { }

	public bool get_HasAttributes() { }

	public bool get_IsEmpty() { }

	public XName get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public string get_Value() { }

	[IteratorStateMachine(typeof(<GetAttributes>d__116))]
	private IEnumerable<XAttribute> GetAttributes(XName name) { }

	private string GetNamespaceOfPrefixInScope(string prefix, XElement outOfScope) { }

	public string GetPrefixOfNamespace(XNamespace ns) { }

	private void ReadElementFrom(XmlReader r, LoadOptions o) { }

	private void ReadElementFromImpl(XmlReader r, LoadOptions o) { }

	public void set_Value(string value) { }

	internal void SetEndElementLineInfo(int lineNumber, int linePosition) { }

	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	internal override void ValidateNode(XNode node, XNode previous) { }

	public override void WriteTo(XmlWriter writer) { }

}

