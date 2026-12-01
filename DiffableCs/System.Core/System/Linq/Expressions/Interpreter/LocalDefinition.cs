namespace System.Linq.Expressions.Interpreter;

internal struct LocalDefinition
{
	private readonly int <Index>k__BackingField; //Field offset: 0x0
	private readonly ParameterExpression <Parameter>k__BackingField; //Field offset: 0x8

	public int Index
	{
		 get { } //Length: 8
	}

	public ParameterExpression Parameter
	{
		 get { } //Length: 8
	}

	internal LocalDefinition(int localIndex, ParameterExpression parameter) { }

	public override bool Equals(object obj) { }

	public int get_Index() { }

	public ParameterExpression get_Parameter() { }

	public override int GetHashCode() { }

}

