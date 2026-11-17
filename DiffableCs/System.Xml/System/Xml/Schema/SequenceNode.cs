namespace System.Xml.Schema;

internal sealed class SequenceNode : InteriorNode
{
	private class DecimalStruct
	{
		private bool isDecimal; //Field offset: 0x10
		private decimal[] dvalue; //Field offset: 0x18

		public decimal[] Dvalue
		{
			 get { } //Length: 8
		}

		public bool IsDecimal
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public DecimalStruct() { }

		public DecimalStruct(int dim) { }

		public decimal[] get_Dvalue() { }

		public bool get_IsDecimal() { }

		public void set_IsDecimal(bool value) { }

	}


	public override bool IsNullable
	{
		 get { } //Length: 348
	}

	public SequenceNode() { }

	public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	public override bool get_IsNullable() { }

}

