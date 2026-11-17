namespace System.Xml.Schema;

internal class NamespaceListNode : SyntaxTreeNode
{
	protected NamespaceList namespaceList; //Field offset: 0x10
	protected object particle; //Field offset: 0x18

	public override bool IsNullable
	{
		 get { } //Length: 56
	}

	public NamespaceListNode(NamespaceList namespaceList, object particle) { }

	public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	public override bool get_IsNullable() { }

	public virtual ICollection GetResolvedSymbols(SymbolsDictionary symbols) { }

}

