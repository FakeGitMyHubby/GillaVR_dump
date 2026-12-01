namespace System.Linq.Expressions;

public sealed class CatchBlock
{
	private readonly ParameterExpression <Variable>k__BackingField; //Field offset: 0x10
	private readonly Type <Test>k__BackingField; //Field offset: 0x18
	private readonly Expression <Body>k__BackingField; //Field offset: 0x20
	private readonly Expression <Filter>k__BackingField; //Field offset: 0x28

	public Expression Body
	{
		 get { } //Length: 8
	}

	public Expression Filter
	{
		 get { } //Length: 8
	}

	public Type Test
	{
		 get { } //Length: 8
	}

	public ParameterExpression Variable
	{
		 get { } //Length: 8
	}

	internal CatchBlock(Type test, ParameterExpression variable, Expression body, Expression filter) { }

	public Expression get_Body() { }

	public Expression get_Filter() { }

	public Type get_Test() { }

	public ParameterExpression get_Variable() { }

	public override string ToString() { }

	public CatchBlock Update(ParameterExpression variable, Expression filter, Expression body) { }

}

