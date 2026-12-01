namespace MS.Internal.Xml.Cache;

internal sealed class XPathDocumentNavigator : XPathNavigator, INativeList<T>
{
	private XPathNode[] _pageCurrent; //Field offset: 0x10
	private XPathNode[] _pageParent; //Field offset: 0x18
	private int _idxCurrent; //Field offset: 0x20
	private int _idxParent; //Field offset: 0x24

	public int LineNumber
	{
		 get { } //Length: 140
	}

	public int LinePosition
	{
		 get { } //Length: 180
	}

	public override string LocalName
	{
		 get { } //Length: 60
	}

	public override string NamespaceURI
	{
		 get { } //Length: 60
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 68
	}

	public override XPathNodeType NodeType
	{
		 get { } //Length: 56
	}

	public override string Prefix
	{
		 get { } //Length: 60
	}

	public override object UnderlyingObject
	{
		 get { } //Length: 16
	}

	public override string Value
	{
		 get { } //Length: 496
	}

	public XPathDocumentNavigator(XPathNode[] pageCurrent, int idxCurrent, XPathNode[] pageParent, int idxParent) { }

	public override XPathNavigator Clone() { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	public override string get_LocalName() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XPathNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override object get_UnderlyingObject() { }

	public override string get_Value() { }

	public int GetPositionHashCode() { }

	public bool HasLineInfo() { }

	public override bool IsSamePosition(XPathNavigator other) { }

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope) { }

	public override bool MoveToNextNamespace(XPathNamespaceScope scope) { }

	public override bool MoveToParent() { }

}

