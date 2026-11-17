namespace System.Xml.XPath;

[DebuggerDisplay("{debuggerDisplayProxy}")]
public abstract class XPathNavigator : XPathItem, Action<DeleteInventoryCollectionResponse>, T
{
	internal static readonly XPathNavigatorKeyComparer comparer; //Field offset: 0x0
	internal static readonly char[] NodeTypeLetter; //Field offset: 0x8
	internal static readonly char[] UniqueIdTbl; //Field offset: 0x10
	internal static readonly int[] ContentKindMasks; //Field offset: 0x18

	public abstract string LocalName
	{
		 get { } //Length: 0
	}

	public abstract string NamespaceURI
	{
		 get { } //Length: 0
	}

	public abstract XmlNameTable NameTable
	{
		 get { } //Length: 0
	}

	public abstract XPathNodeType NodeType
	{
		 get { } //Length: 0
	}

	public abstract string Prefix
	{
		 get { } //Length: 0
	}

	public virtual IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 72
	}

	public override object TypedValue
	{
		 get { } //Length: 724
	}

	public virtual object UnderlyingObject
	{
		 get { } //Length: 8
	}

	public override bool ValueAsBoolean
	{
		 get { } //Length: 700
	}

	public override DateTime ValueAsDateTime
	{
		 get { } //Length: 708
	}

	public override double ValueAsDouble
	{
		 get { } //Length: 708
	}

	public override int ValueAsInt
	{
		 get { } //Length: 708
	}

	public override long ValueAsLong
	{
		 get { } //Length: 708
	}

	public override Type ValueType
	{
		 get { } //Length: 484
	}

	public override XmlSchemaType XmlType
	{
		 get { } //Length: 392
	}

	private static XPathNavigator() { }

	protected XPathNavigator() { }

	public abstract XPathNavigator Clone() { }

	public abstract string get_LocalName() { }

	public abstract string get_NamespaceURI() { }

	public abstract XmlNameTable get_NameTable() { }

	public abstract XPathNodeType get_NodeType() { }

	public abstract string get_Prefix() { }

	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	public override object get_TypedValue() { }

	public virtual object get_UnderlyingObject() { }

	public override bool get_ValueAsBoolean() { }

	public override DateTime get_ValueAsDateTime() { }

	public override double get_ValueAsDouble() { }

	public override int get_ValueAsInt() { }

	public override long get_ValueAsLong() { }

	public override Type get_ValueType() { }

	public override XmlSchemaType get_XmlType() { }

	public virtual IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	public abstract bool IsSamePosition(XPathNavigator other) { }

	internal static bool IsText(XPathNodeType type) { }

	public virtual string LookupNamespace(string prefix) { }

	public virtual string LookupPrefix(string namespaceURI) { }

	public abstract bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope) { }

	public virtual bool MoveToNamespace(string name) { }

	public abstract bool MoveToNextNamespace(XPathNamespaceScope namespaceScope) { }

	public abstract bool MoveToParent() { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	public override object ValueAs(Type returnType, IXmlNamespaceResolver nsResolver) { }

}

